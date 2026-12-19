using nbp.Infrastructure.Deezer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace nbp.Controllers;

[ApiController]
[Route("api/songs")]
public class SongController : ControllerBase
{
    private readonly SongService _songs;
    private readonly IDeezerService _deezer;
    public record ImportSongRequest(long DeezerId);
    public SongController(SongService songs, IDeezerService deezer)
    {
        _songs = songs;
        _deezer = deezer;
    }

    [Authorize]
    [HttpPost("import")]
    public async Task<IActionResult> Import(ImportSongRequest req)
    {
        var song = await _songs.ImportAsync(req.DeezerId);
        return song is null ? NotFound("Pesma ne postoji na Deezeru.") : Ok(song);
    }
    public record CreateSongRequest(string Title, long ArtistId, string Album, string CoverUrl, long? DeezerId);

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if(string.IsNullOrWhiteSpace(q))
        {
            return BadRequest("Parametar q je obavezan");
        }
        return Ok(await _deezer.SearchTracksAsync(q));
    }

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

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateSongRequest req)
    {
        var song = await _songs.CreateAsync(req.Title, req.ArtistId, req.Album, req.CoverUrl, req.DeezerId);
        if (song is null) return BadRequest("Izvodjac ne postoji.");
        return CreatedAtAction(nameof(Get), new {id = song.Id}, song);
    }

    [Authorize]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        return await _songs.DeleteAsync(id) ? NoContent() : NotFound();
    }
}