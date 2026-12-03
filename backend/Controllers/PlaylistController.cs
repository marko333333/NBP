namespace nbp.Controllers;
[ApiController]
[Route("api/playlists")]
public class PlaylistController : ControllerBase
{
    private readonly PlaylistService _playlists;
    public PlaylistController(PlaylistService playlists) => _playlists = playlists;
    public record CreatePlaylistRequest(long OwnerId, string Name);
    public record RenameRequest(string Name);

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {
        var playlist = await _playlists.GetAsync(id);
        return playlist is null ? NotFound() : Ok(playlist);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePlaylistRequest req)
    {
        var playlist = await _playlists.CreateAsync(req.OwnerId, req.Name);
        if (playlist is null) return BadRequest("Korisnik ne postoji.");
        return CreatedAtAction(nameof(Get), new {id = playlist.Id}, playlist);
    }

    [HttpGet("user/{userId:long}")]
    public async Task<IActionResult> GetByUserAsync(long userId)
    {
        return Ok(await _playlists.GetByUserPlaylistAsync(userId));
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Rename(long id, RenameRequest req)
    {
        return  await _playlists.RenameAsync(id, req.Name) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        return await _playlists.DeleteAsync(id) ? NoContent() : NotFound();
    }

    [HttpGet("{id:long}/songs")]
    public async Task<IActionResult> GetSongs(long id)
    {
        return Ok(await _playlists.GetSongsAsync(id));
    }
        
    [HttpPost("{id:long}/songs/{songId:long}")]
    public async Task<IActionResult> AddSong(long id, long songId)
    {
        return await _playlists.AddSongAsync(id, songId) ? Ok() : NotFound();
    }

    [HttpDelete("{id:long}/songs/{songId:long}")]
    public async Task<IActionResult> RemoveSong(long id, long songId)
    {
        return await _playlists.RemoveSongAsync(id, songId) ? NoContent() : NotFound();
    }

}