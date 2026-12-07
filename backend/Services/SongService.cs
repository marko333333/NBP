public class SongService
{
    private readonly IDatabase _db;
    private readonly ArtistService _artists;//nije jos dodato
    private readonly IDeezerService _deezer;
     public SongService(IDatabase db, ArtistService artists, IDeezerService deezer)
    {
        _db = db;
        _artists = artists;
        _deezer = deezer;
    }

    private static HashEntry[] ToHash(Song s) => new HashEntry[]//konverter iz c# objekta u redis hash formata
    {
        new("id", s.Id),
        new("title", s.Title),
        new("artistId", s.ArtistId),
        new("album", s.Album),
        new("coverUrl", s.CoverUrl),
        new("deezerId", s.DeezerId?.ToString() ?? "")
    };

    private static Song? FromHash(HashEntry[] h)//hash redis->c# objekat
    {
        if (h.Length == 0) return null;
        var d = h.ToDictionary(e => (string)e.Name!, e => (string)e.Value!);
        return new Song
        {
            Id = long.Parse(d["id"]),
            Title = d["title"],
            ArtistId = long.Parse(d["artistId"]),
            Album = d["album"],
            CoverUrl = d["coverUrl"],
            DeezerId = d["deezerId"] == "" ? null : long.Parse(d["deezerId"])
        };
    }

    public async Task<Song?> ImportAsync(long deezerId)
    {
        var existing = await _db.StringGetAsync(RedisKeys.SongByDeezerId(deezerId));
        if (existing.HasValue)
        {
            var song = await GetAsync((long)existing);
            if (song is not null) return song;
        }

        var track = await _deezer.GetTrackAsync(deezerId);
        if (track is null) return null;
        //odkomentarisi i nadji artista kada se implementira
        //Artist
       // var artist = await _artists

        // var created = await CreateAsync(
        //     track.Title, artist.Id, track.Album, track.CoverUrl, track.DeezerId);
        // if (created is null) return null;

        //await _db.StringSetAsync(RedisKeys.SongByDeezerId(deezerId), created.Id);
        //return created;
        return null;//zakomentarisi kasnije
    }

    public async Task<Song?> CreateAsync(string title, long artistId, string album, string coverUrl, long? deezerId)
    {
       if(!await _db.KeyExistsAsync(RedisKeys.Artist(artistId))) return null;

       var id = await _db.StringIncrementAsync(RedisKeys.NextId("song"));
       var song = new Song
       {
         Id = id,
         Title = title,
         ArtistId = artistId,
         Album = album,
         CoverUrl = coverUrl,
         DeezerId = deezerId  
       };

       await _db.HashSetAsync(RedisKeys.Song(id), ToHash(song));
       await _db.SetAddAsync(RedisKeys.Songs, id);
       return song;
    }
    public async Task<Song?> GetAsync(long id)
    {
        return FromHash(await _db.HashGetAllAsync(RedisKeys.Song(id)));
    }
    public async Task<List<Song>> GetAllAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.Songs);
        var result = new List<Song>();
        foreach(var id in ids)
        {
            var s = await GetAsync((long)id);
            if(s is not null) result.Add(s);
        }
        return result;
    }
    
    public async Task<bool> DeleteAsync(long id)
    {
        await _db.SetRemoveAsync(RedisKeys.Songs, id);
        return await _db.KeyDeleteAsync(RedisKeys.Song(id));
    }
}