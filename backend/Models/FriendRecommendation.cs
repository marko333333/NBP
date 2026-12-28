public class FriendRecommendation
{
    public long Id { get; set; }

    public int MutualFriendsCount { get; set; }
    public List<long> MutualFriendIds { get; set; } = new();

    public int SharedArtistsCount { get; set; }
    public List<long> SharedArtistIds { get; set; } = new();

    public int SharedSongs { get; set; }
    public int Score { get; set; }
}