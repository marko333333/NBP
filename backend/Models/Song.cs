namespace nbp.Core.Models;

public class Song
{
    public long Id{get;set;}
    public string Title{get;set;}
    public long ArtistId{get;set;}
    public string Album{get;set;}
    public string CoverUrl{get;set;}
    public long? DeezerId{get;set;}//iframe na frontendu
}