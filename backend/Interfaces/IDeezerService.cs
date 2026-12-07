namespace nbp.Core.Interfaces;

public interface IDeezerService
{
    //https://developers.deezer.com/api/search
    Task<List<DeezerTrackResult>> SearchTracksAsync(string query, int limit = 10);//limit je 50 u deezer dokumentaciji//10
    Task<DeezerTrackResult> GetTrackAsync(long deezerId);
}