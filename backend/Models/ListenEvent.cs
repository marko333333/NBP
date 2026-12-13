namespace nbp.Core.Models;

public class ListenEvent
{
    public string Id { get; set; } = ""; 
    public long UserId{get;set;}
    public long SongId{get;set;}
    public long ArtistId {get;set;}
    public DateTime ListenedAt{get;set;} = DateTime.UtcNow;
}