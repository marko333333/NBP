[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{   
    // Request modeli
    public record CreateUserRequest(
        string Username,
        string Email,
        string Password
    );

    public record LoginRequest(
        string Username,
        string Password
    );

    public record UpdateProfileRequest(
        string? Username,
        string? Email
    );

    public record UpdatePasswordRequest(
        string NewPassword
    );
    private readonly UserService _users;
    public UserController(UserService users) => _users = users;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _users.GetAllAsync();

        var response = users.Select(u => new UserResponse
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {
        var user = await _users.GetAsync(id);

        if (user == null)
            return NotFound();

        var response = new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        };

        return Ok(response);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CreateUserRequest request)
    {
        var user = await _users.CreateAsync(request.Username, request.Email, request.Password);

        if (user == null)
            return BadRequest();

        var response = new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        };

        return CreatedAtAction(nameof(Get), new { id = user.Id }, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _users.AuthenticateAsync(request.Username, request.Password);

        if (user == null)
            return Unauthorized("Neuspesna autentifikacija. Proverite korisnicko ime i lozinku.");

        var response = new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        };

        return Ok(response);
    }

    [HttpPut("{id:long}/password")]
    public async Task<IActionResult> UpdatePassword([FromRoute] long id, [FromBody] UpdatePasswordRequest request)
    {   
        var user = await _users.GetAsync(id);

        if (user == null)
            return NotFound();
            
        var result = await _users.UpdatePasswordAsync(id, request.NewPassword);

        if (!result)
            return BadRequest("Neuspesno azuriranje lozinke.");

        return NoContent();
    }

    [HttpPut("{id:long}/profile")]
    public async Task<IActionResult> UpdateProfile([FromRoute] long id, [FromBody] UpdateProfileRequest request)
    {
        var user = await _users.GetAsync(id);

        if (user == null)
            return NotFound();

        var result = await _users.UpdateProfileAsync(id, request.Username, request.Email);

        if (!result)
            return BadRequest("Neuspesno azuriranje profila. Username ili email vec postoji.");

        var updatedUser = await _users.GetAsync(id);

        var response = new UserResponse
        {
            Id = updatedUser!.Id,
            Username = updatedUser.Username,
            Email = updatedUser.Email
        };

        return Ok(response);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete([FromRoute] long id)
    {
        var result = await _users.DeleteAsync(id);

        if (!result)
            return BadRequest("Neuspesno brisanje korisnika.");

        return NoContent();
    }

}