using System.Net.Sockets;

namespace nbp.Infrastructure.Redis;

public static class RedisKeys
{
    public const string Artists = "artists";
    public const string Users = "users";
    public static string NextId(string entity)
    {
        return $"counter:{entity}";
    }

    public static string Song(long id)
    {
        return $"song:{id}";
    }

    public static string Playlist(long id)
    {
        return $"playlist:{id}";
    }

    public static string PlaylistSongs(long id)
    {
        return $"playlist:{id}:songs";
    }

    public static string UserPlaylists(long userId)
    {
        return $"user:{userId}:playlists";
    }

    public static string Artist(long id)
    {
        return $"artist:{id}";
    }

    public static string User(long id)
    {
        return $"user:{id}";
    }
    public static string UserByUsername(string username)
    {
        return $"user:username:{username.Trim().ToLowerInvariant()}";
    }
    public static string UserByEmail(string email)
    {
        return $"user:email:{email.Trim().ToLowerInvariant()}";
    }
    public const string Songs = "songs";//Set svih ID-jeva pesama (za pregled kataloga)

    public static string SongByDeezerId(long deezerId)
    {
        return $"song:deezer:{deezerId}";
    }

    public static string ArtistByDeezerId(long deezerId)
    {
        return $"artist:deezer:{deezerId}";
    }

    public const string Listens = "listens";//stream svih slusanja
    public const string LeaderboardSongs = "leaderboard:songs";
    public const string LeaderboardArtists = "leaderboard:artists";

    public static string UserListens(long userId)//stream slusanja jednog korisnika
    {
      return $"user:{userId}:listens";   
    } 
        
    public static string TopSongs(long userId)
    {
        return $"user:{userId}:top:songs";
    }

    public static string TopArtists(long userId)
    {
        return $"user:{userId}:top:artists";  
    }

    public static string Friends(long userId)
    {
        return $"user:{userId}:friends";     
    }
}