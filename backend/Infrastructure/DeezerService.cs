using System.Net.Http.Json;
using System.Text.Json.Serialization;
using nbp.Core.Models;
using nbp.Core.Interfaces;

namespace nbp.Infrastructure.Deezer;

public class DeezerService : IDeezerService
{
    private readonly HttpClient _http;
    public DeezerService(HttpClient http){_http = http;}

    //deezer responses
    //https://developers.deezer.com/api/chart
    //kasnije mozemo i ovo da dodamo : artist object containing : id, name, link, picture, picture_small, picture_medium, picture_big, picture_xl, radio
    //album : album object containing : id, title, cover, cover_small, cover_medium, cover_big, cover_xl

    private record ArtistItem(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("name")] string Name
    );

    private record AlbumItem(
        [property: JsonPropertyName("title")] string Title,
        [property: JsonPropertyName("cover_medium")] string CoverMedium
    );
    private record TrackItem(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("title")] string Title,
        [property: JsonPropertyName("duration")] int Duration,
        [property: JsonPropertyName("artist")] ArtistItem Artist,
        [property: JsonPropertyName("album")] AlbumItem Album
    );
    private static DeezerTrackResult ToResult(TrackItem t)
    {
        return new(
            t.Id, t.Title, t.Artist.Id, t.Artist.Name, t.Album.Title, t.Album.CoverMedium, t.Duration
        );
    }
    private record SearchResponses([property:JsonPropertyName("data")] List<TrackItem>? Data);
    public async Task<List<DeezerTrackResult>> SearchTracksAsync(string query, int limit = 10)//50
    {
        var url = $"search?q={Uri.EscapeDataString(query)}&limit={limit}";
        var response = await _http.GetFromJsonAsync<SearchResponses>(url);
        return (response?.Data ?? new()).Select(ToResult).ToList();
    }

    public async Task<DeezerTrackResult> GetTrackAsync(long deezerId)
    {
        var track = await _http.GetFromJsonAsync<TrackItem>($"track/{deezerId}");
        if(track is null){return null;}
        var trackNotFound = track.Id == 0;
        if(trackNotFound){return null;}
        return ToResult(track);
    }
}