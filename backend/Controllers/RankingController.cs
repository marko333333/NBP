using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/rankings")]
[Authorize]
public class RankingController : ControllerBase
{
    private readonly RankingService _rankings;

    public RankingController(RankingService rankings)
    {
        _rankings = rankings;
    }

    [HttpGet("songs")]
    public async Task<IActionResult> GetTopSongs([FromQuery] int count = 10)
    {
        return Ok(await _rankings.GetTopSongsAsync(RedisKeys.LeaderboardSongs, Math.Clamp(count , 1, 100)));
    }
    [HttpGet("artists")]
    public async Task<IActionResult> GetTopArtists([FromQuery] int count = 10)
    {
        return Ok(await _rankings.GetTopArtistsAsync(RedisKeys.LeaderboardArtists, Math.Clamp(count, 1, 100)));
    }
}