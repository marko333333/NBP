using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[ApiController]
[Route("api")]
[Authorize]
public class ListenController: ControllerBase
{
    private readonly ListeningServices _listening;
    private readonly RankingService _rankings;

    public record RecordListenRequest(long SongId);

    public ListenController(ListeningServices listening, RankingService rankings)
    {
        _listening = listening;
        _rankings = rankings;
    }

    //posto koristimo jwt token, u jwt tokenu je prva vrednost userId
    private long? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return long.TryParse(userId, out var id) ? id : null;
    }

    private bool IsCurrentUser(long userId)
    {
        return GetCurrentUserId() == userId;
    }

    [HttpPost("listens")]
    public async Task<IActionResult> Record([FromBody] RecordListenRequest req)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var listen = await _listening.RecordAsync(userId.Value, req.SongId);

        return listen is null ? NotFound("Pesma ne postoji.") : Ok(listen);
    }

    [HttpGet("users/{userId:long}/listens")]
    public async Task<IActionResult> GetHistory(long userId, [FromQuery] int count = 20)
    {   
        if (!IsCurrentUser(userId))
            return Forbid();
        return Ok(await _listening.GetHistoryAsync(userId, Math.Clamp(count, 1, 100)));//if value < > min/max retuns(clamp)
    }

    [HttpGet("users/{userId:long}/top/songs")]
    public async Task<IActionResult> GetUserTopSongs(long userId, [FromQuery] int count = 5)
    {   
        if (!IsCurrentUser(userId))
            return Forbid();
        return Ok(await _rankings.GetTopSongsAsync(RedisKeys.TopSongs(userId), Math.Clamp(count, 1, 50)));
    }

    [HttpGet("users/{userId:long}/top/artists")]
    public async Task<IActionResult> GetUserTopArtists(long userId, [FromQuery] int count = 5)
    {   
        if (!IsCurrentUser(userId))
            return Forbid();
        return Ok(await _rankings.GetTopArtistsAsync(RedisKeys.TopArtists(userId), Math.Clamp(count, 1, 50)));
    }

   [HttpGet("listens/artists")]
    public async Task<IActionResult> GetDistinctSongsPerArtist()
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        return Ok(await _listening.GetDistinctSongsPerArtistAsync(userId.Value));
    }
}