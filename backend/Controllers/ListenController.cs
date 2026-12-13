
[ApiController]
[Route("api")]
public class ListenController: ControllerBase
{
    private readonly ListeningServices _listening;
    private readonly RankingService _rankings;

    public record RecordListenRequest(long UserId, long SongId);

    public ListenController(ListeningServices listening, RankingService rankings)
    {
        _listening = listening;
        _rankings = rankings;
    }

    [HttpPost("listens")]
    public async Task<IActionResult> Record([FromBody] RecordListenRequest req)
    {
        var listen = await _listening.RecordAsync(req.UserId, req.SongId);
        return listen is null ? NotFound("Korisnik ili pesma ne postoje") : Ok(listen);
    }

    [HttpGet("users/{userId:long}/listens")]
    public async Task<IActionResult> GetHistory(long userId, [FromQuery] int count = 20)
    {
        return Ok(await _listening.GetHistoryAsync(userId, Math.Clamp(count, 1, 100)));//if value < > min/max retuns(clamp)
    }

    [HttpGet("users/{userId:long}/top/songs")]
    public async Task<IActionResult> GetUserTopSongs(long userId, [FromQuery] int count = 5)
    {
        return Ok(await _rankings.GetTopSongsAsync(RedisKeys.TopSongs(userId), Math.Clamp(count, 1, 50)));
    }

    [HttpGet("users/{userId:long}/top/artists")]
    public async Task<IActionResult> GetUserTopArtists(long userId, [FromQuery] int count = 5)
    {
        return Ok(await _rankings.GetTopArtistsAsync(RedisKeys.TopArtists(userId), Math.Clamp(count, 1, 50)));
    }
}