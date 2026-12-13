
[ApiController]
[Route("api")]
public class ListenController: ControllerBase
{
    private readonly ListeningServices _listening;

    public record RecordListenRequest(long UserId, long SongId);

    public ListenController(ListeningServices listening)
    {
        _listening = listening;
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
}