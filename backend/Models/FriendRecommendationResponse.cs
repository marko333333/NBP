public class FriendRecommendationResponse
{
    public long Id{get;set;}
    public string Username {get;set;} ="";
    public string Email {get;set;} = "";
    //user response deo
    public int MutualFriends {get;set;}
    public int SharedArtists {get;set;}
    public int SharedSongs {get;set;}
    public int Score{get;set;}//po ovome se rangira predlog prijatelja
    public string Reason {get;set;} = "";
}