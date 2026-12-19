namespace nbp.Controllers;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[ApiController]
[Route("api/playlists")]
[Authorize]
public class PlaylistController : ControllerBase
{
    private readonly PlaylistService _playlists;
    public PlaylistController(PlaylistService playlists) => _playlists = playlists;
    public record CreatePlaylistRequest(string Name);
    public record RenameRequest(string Name);

     // uzimamo ID korisnika iz JWT tokena.
    private long? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return long.TryParse(userId, out var id) ? id : null;
    }

    // proveravamo da li playlista pripada prijavljenom korisniku.
    private async Task<bool> IsPlaylistOwner(long playlistId)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return false;

        var playlist = await _playlists.GetAsync(playlistId);

        return playlist != null && playlist.OwnerId == userId.Value;
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {   
        if (!await IsPlaylistOwner(id))
            return NotFound();

        var playlist = await _playlists.GetAsync(id);
        return playlist is null ? NotFound() : Ok(playlist);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePlaylistRequest req)
    {   
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();
        var playlist = await _playlists.CreateAsync(userId.Value, req.Name);
        if (playlist is null) return BadRequest("Korisnik ne postoji.");
        return CreatedAtAction(nameof(Get), new {id = playlist.Id}, playlist);
    }

    [HttpGet("user/{userId:long}")]
    public async Task<IActionResult> GetByUserAsync(long userId)
    {   
        if (GetCurrentUserId() != userId)
            return Forbid();
        return Ok(await _playlists.GetByUserPlaylistAsync(userId));
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Rename(long id, RenameRequest req)
    {   
        if (!await IsPlaylistOwner(id))
            return NotFound();
        return  await _playlists.RenameAsync(id, req.Name) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {   
        if (!await IsPlaylistOwner(id))
            return NotFound();
        return await _playlists.DeleteAsync(id) ? NoContent() : NotFound();
    }

    [HttpGet("{id:long}/songs")]
    public async Task<IActionResult> GetSongs(long id)
    {   
        if (!await IsPlaylistOwner(id))
            return NotFound();
        return Ok(await _playlists.GetSongsAsync(id));
    }
        
    [HttpPost("{id:long}/songs/{songId:long}")]
    public async Task<IActionResult> AddSong(long id, long songId)
    {   
        if (!await IsPlaylistOwner(id))
            return NotFound();

        return await _playlists.AddSongAsync(id, songId) ? Ok() : NotFound();
    }

    [HttpDelete("{id:long}/songs/{songId:long}")]
    public async Task<IActionResult> RemoveSong(long id, long songId)
    {   
        if (!await IsPlaylistOwner(id))
            return NotFound();
        return await _playlists.RemoveSongAsync(id, songId) ? NoContent() : NotFound();
    }

}