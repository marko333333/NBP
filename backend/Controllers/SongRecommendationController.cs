using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace nbp.Controllers;

[ApiController]
[Route("api/recommendations")]
[Authorize]
public class SongRecommendationController : ControllerBase
{
    private readonly SongRecommendationService _recommendations;
    private readonly SongService _songs;

    public SongRecommendationController(SongRecommendationService recommendations,SongService songs)
    {
        _recommendations = recommendations;
        _songs = songs;
    }

    [HttpGet("songs")]
    public async Task<IActionResult> GetSongRecommendations(
        [FromQuery] int limit = 10)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userIdValue, out var userId))
            return Unauthorized();

        limit = Math.Clamp(limit, 1, 50);

        var songIds = await _recommendations.GetRecommendedSongIdsAsync(userId, limit);

        var songs = new List<Song>();

        foreach (var songId in songIds)
        {
            var song = await _songs.GetAsync(songId);

            if (song is not null)
                songs.Add(song);
        }

        return Ok(songs);
    }
}