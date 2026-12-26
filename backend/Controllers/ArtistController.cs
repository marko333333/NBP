using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
[ApiController]
[Route("api/artists")]
public class ArtistController : ControllerBase
{
    private readonly ArtistService _artists;
    private readonly ArtistDeletionService _artistDeletion;
   public ArtistController(ArtistService artists,ArtistDeletionService artistDeletion)
    {
        _artists = artists;
        _artistDeletion = artistDeletion;
    }

    //podaci koji se salju prilikom kreiranja izvodjaca
    public record CreateArtistRequest(string Name,long? DeezerId);

    //podatak koji se salje prilikom izmene imena
    public record RenameArtistNameRequest(string Name);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var artists = await _artists.GetAllAsync();
        return Ok(artists);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get([FromRoute] long id)
    {
        var artist = await _artists.GetAsync(id);
        if (artist == null)
            return NotFound();
        return Ok(artist);
    }

    [HttpGet("deezer/{deezerId:long}")]
    public async Task<IActionResult> GetByDeezerId([FromRoute] long deezerId)
    {
        var artist = await _artists.GetByDeezerIdAsync(deezerId);
        if (artist == null)
            return NotFound();
        return Ok(artist);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateArtistRequest request)
    {   
        if(string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Ime ne sme biti prazno");
        var artist = await _artists.CreateAsync(request.Name, request.DeezerId);
        if (artist == null)
            return BadRequest("Neuspesno kreiranje izvodjaca");
        return CreatedAtAction(nameof(Get), new { id = artist.Id }, artist);
    }

    [Authorize]
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update([FromRoute] long id, [FromBody] RenameArtistNameRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.Name))
            return BadRequest("Ime ne sme biti prazno");

        var result = await _artists.UpdateAsync(id, request.Name);

        if (!result)
            return NotFound();

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete([FromRoute] long id)
    {
        var result = await _artistDeletion.DeleteAsync(id);
        if (!result)
            return NotFound();
        return NoContent();
    }

}