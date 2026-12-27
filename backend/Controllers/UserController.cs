using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[ApiController]
[Route("api/users")]
[Authorize]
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

    public record LoginResponse(
        string Token,
        UserResponse User
    );
    private readonly UserService _users;
    private readonly JwtTokenService _jwtTokenService;
    private readonly UserDeletionService _userDeletion;
    public UserController(UserService users,JwtTokenService jwtTokenService, UserDeletionService userDeletion)
    {
        _users = users;
        _jwtTokenService = jwtTokenService;
        _userDeletion=userDeletion;
    }

    private bool IsCurrentUser(long id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return long.TryParse(userId, out var currentUserId) && currentUserId == id;
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {   
        if (!IsCurrentUser(id))
            return Forbid();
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

    [AllowAnonymous]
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

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _users.AuthenticateAsync(request.Username, request.Password);

        if (user == null)
            return Unauthorized("Neuspesna autentifikacija. Proverite korisnicko ime i lozinku.");

        var token = _jwtTokenService.GenerateToken(user);

        var response = new LoginResponse(
            token,
            new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            }
        );

        return Ok(response);
    }

    [HttpPut("{id:long}/password")]
    public async Task<IActionResult> UpdatePassword([FromRoute] long id, [FromBody] UpdatePasswordRequest request)
    {  
        if (!IsCurrentUser(id))
            return Forbid(); 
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
        if (!IsCurrentUser(id))
            return Forbid();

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
        if (!IsCurrentUser(id))
            return Forbid();
        var result = await _userDeletion.DeleteAsync(id);

        if (!result)
            return BadRequest("Neuspesno brisanje korisnika");

        return NoContent();
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string query)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!long.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var users = await _users.SearchAsync(query, userId);

        var response = users.Select(user => new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        }).ToList();

        return Ok(response);
    }

}