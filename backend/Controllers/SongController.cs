namespace nbp.Controllers;

[ApiController]
[Route("api/songs")]
public class SongController : ControllerBase
{
    private readonly SongService _songs;
    public SongController(SongService songs) => _songs = songs;
    public record CreateSongRequest(string Title, long ArtistId, string Album, string CoverUrl, long? DeezerId);

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {
        var song = await _songs.GetAsync(id);
        return song is null ? NotFound() : Ok(song);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _songs.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSongRequest req)
    {
        var song = await _songs.CreateAsync(req.Title, req.ArtistId, req.Album, req.CoverUrl, req.DeezerId);
        if (song is null) return BadRequest("Izvodjac ne postoji.");
        return CreatedAtAction(nameof(Get), new {id = song.Id}, song);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        return await _songs.DeleteAsync(id) ? NoContent() : NotFound();
    }
}