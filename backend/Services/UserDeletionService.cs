public class UserDeletionService
{
    private readonly IDatabase _db;
    private readonly PlaylistService _playlists;
    private readonly UserService _users;

    private readonly GraphSyncService _graph;

    public UserDeletionService(IDatabase db,PlaylistService playlists,UserService users, GraphSyncService graph)
    {
        _db = db;
        _playlists = playlists;
        _users = users;
        _graph = graph;
    }

    public async Task<bool> DeleteAsync(long userId)
    {
        //proveravamo da li korisnik postoji
        var user = await _users.GetAsync(userId);

        if (user is null)
            return false;

        //brisemo sve plejliste korisnika
        var playlists = await _playlists.GetByUserPlaylistAsync(userId);

        foreach (var playlist in playlists)
        {
            await _playlists.DeleteAsync(playlist.Id);
        }

        //ucitavamo sva slusanja ovog korisnika
        var userListens = await _db.StreamRangeAsync(RedisKeys.UserListens(userId));

        //brojimo slusanja svake pesme i izvodjaca
        var songCounts = new Dictionary<long, int>();
        var artistCounts = new Dictionary<long, int>();

        foreach (var entry in userListens)
        {
            var values = entry.Values.ToDictionary(x => (string)x.Name!,x => (string)x.Value!);

            long songId = long.Parse(values["songId"]);
            long artistId = long.Parse(values["artistId"]);

            songCounts[songId] = songCounts.GetValueOrDefault(songId) + 1;

            artistCounts[artistId] = artistCounts.GetValueOrDefault(artistId) + 1;
        }

        //uklanjamo slusanja korisnika iz zajednickog streama
        var allListens = await _db.StreamRangeAsync(RedisKeys.Listens);

        foreach (var entry in allListens)
        {
            var userIdEntry = entry.Values.FirstOrDefault(x => x.Name == "userId");

            if (long.TryParse(userIdEntry.Value.ToString(), out var id)
                && id == userId)
            {
                await _db.StreamDeleteAsync(
                    RedisKeys.Listens,
                    new RedisValue[] { entry.Id });
            }
        }

        //umanjujemo zajednicke rang-liste
        foreach (var item in songCounts)
        {
            var  score=await _db.SortedSetIncrementAsync(RedisKeys.LeaderboardSongs,item.Key,-item.Value);
            //ako nema vise slusanja, uklanjamo pesmu iz rang liste
            if(score<=0)
            {
                await _db.SortedSetRemoveAsync(RedisKeys.LeaderboardSongs,item.Key);
            }
        }

        foreach (var item in artistCounts)
        {
           var score= await _db.SortedSetIncrementAsync(RedisKeys.LeaderboardArtists, item.Key,-item.Value);

            //ako vise nema slusanja, uklanjamo izvodjaca iz rang-liste
            if (score <= 0)
            {
                await _db.SortedSetRemoveAsync(RedisKeys.LeaderboardArtists,item.Key);
            }
        }

        //brisemo licne istorije i statistike
        await _db.KeyDeleteAsync(RedisKeys.UserListens(userId));
        await _db.KeyDeleteAsync(RedisKeys.TopSongs(userId));
        await _db.KeyDeleteAsync(RedisKeys.TopArtists(userId));
        await _db.KeyDeleteAsync(RedisKeys.UserPlaylists(userId));
        await _db.KeyDeleteAsync(RedisKeys.Friends(userId));

        var deleted = await _users.DeleteAsync(userId);
        if(deleted)
            await _graph.DeleteUserAsync(userId);//sinhronizacija sa neo4j
        return deleted;
    }
}