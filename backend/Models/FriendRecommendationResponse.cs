public class FriendRecommendationResponse
{
    public long Id{get;set;}
    public string Username {get;set;} ="";
    public string Email {get;set;} = "";
    //user response deo
    public int MutualFriendsCount { get; set; }
    public List<string> MutualFriendNames { get; set; } = new();

    public int SharedArtistsCount { get; set; }
    public List<string> SharedArtistNames { get; set; } = new();

    public int SharedSongs { get; set; }
    public int Score { get; set; }
}