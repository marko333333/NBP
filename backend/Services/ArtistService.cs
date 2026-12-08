public class ArtistService
{
    private readonly IDatabase _db;
     public ArtistService(IDatabase db)
    {
        _db = db;
    }

    //C# objekat->Redis Hash
    private static HashEntry[] ToHash(Artist a)=>new HashEntry[]
    {
        new("id",a.Id),
        new("name",a.Name),
        new("deezerId",a.DeezerId?.ToString() ?? "")

    };

    //Redis Hash->C# objekat
    private static Artist? FromHash(HashEntry[] h)
    {
        if(h.Length==0) return null;

        var d=h.ToDictionary(
            e=>(string)e.Name!,
            e=>(string)e.Value!
        
        );
        return new Artist
        {
            Id=long.Parse(d["id"]),
            Name=d["name"],
            DeezerId=d["deezerId"]==""?null:long.Parse(d["deezerId"])
        };
    }

    public async Task<Artist?> CreateAsync(string name,long? deezerId=null)
    {
        if(string.IsNullOrWhiteSpace(name)) return null;

        if(deezerId.HasValue)
        {
            var existingId=await _db.StringGetAsync(RedisKeys.ArtistByDeezerId(deezerId.Value));
            if(existingId.HasValue)
            {
                var existingArtist=await GetAsync((long)existingId);

                if(existingArtist!=null)
                {
                    return existingArtist;
                }
            }
        }

        var id=await _db.StringIncrementAsync(RedisKeys.NextId("artist")); 
        var artist=new Artist
        {
            Id=id,
            Name=name,
            DeezerId=deezerId
        };

        await _db.HashSetAsync(RedisKeys.Artist(id),ToHash(artist));
        await _db.SetAddAsync(RedisKeys.Artists,id);
        if(deezerId.HasValue)
        {
            await _db.StringSetAsync(RedisKeys.ArtistByDeezerId(deezerId.Value),id);
        }

        return artist;
    }  

    public async Task<Artist?> GetAsync(long id)
    {
        var hash=await _db.HashGetAllAsync(RedisKeys.Artist(id));
        return FromHash(hash);
    }

    public async Task<List<Artist>> GetAllAsync()
    {
        var ids=await _db.SetMembersAsync(RedisKeys.Artists);
        var artists=new List<Artist>();
        foreach(var id in ids)
        {
            var artist=await GetAsync((long)id);
            if(artist!=null)
            {
                artists.Add(artist);
            }
        }
        return artists;
    }

    public async Task<Artist?> GetByDeezerIdAsync(long deezerId)
    {
        var id=await _db.StringGetAsync(RedisKeys.ArtistByDeezerId(deezerId));
        if(!id.HasValue) return null;
        return await GetAsync((long)id);
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var artist=await GetAsync(id);
        if(artist==null) return false;

        await _db.KeyDeleteAsync(RedisKeys.Artist(id));
        await _db.SetRemoveAsync(RedisKeys.Artists,id);
        if(artist.DeezerId.HasValue)
        {
            await _db.KeyDeleteAsync(RedisKeys.ArtistByDeezerId(artist.DeezerId.Value));
        }
        return true;
    }

    public async Task<bool> UpdateAsync(long id, string newName)
{
    if (string.IsNullOrWhiteSpace(newName))
        return false;

    var artist = await GetAsync(id);

    if (artist == null)
        return false;

    artist.Name = newName;

    await _db.HashSetAsync(RedisKeys.Artist(id),"name",newName);

    return true;
}


}