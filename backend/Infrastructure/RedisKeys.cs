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
}