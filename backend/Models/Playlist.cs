namespace nbp.Core.Models;

public class Playlist//lista pesama nije ovde jer se u redisu cuva poseban list kljuc
{
    public long Id{get;set;}
    public string Name{get;set;}
    public long OwnerId{get;set;}
    public DateTime CreatedAt{get;set;}
    //public List<Song> Songs{get;set;} 
}