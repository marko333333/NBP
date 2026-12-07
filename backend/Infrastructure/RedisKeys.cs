using System.Net.Sockets;

namespace nbp.Infrastructure.Redis;

public static class RedisKeys
{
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
        return $"playlist:{id} songs";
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
    public const string Songs = "songs";//Set svih ID-jeva pesama (za pregled kataloga)

    public static string SongByDeezerId(long deezerId)
    {
        return $"song:deezer:{deezerId}";
    }

    public static string ArtistByDeezerId(long deezerId)
    {
        return $"artist:deezer:{deezerId}";
    }
}