namespace nbp.Core.Models;

public class ListenEvent
{
    public long UserId{get;set;}
    public long SongId{get;set;}
    public DateTime ListenedAt{get;set;} = DateTime.UtcNow;
}