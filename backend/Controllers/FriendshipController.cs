using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using nbp.Core.Models;

namespace nbp.Controllers;

[ApiController]
[Route("api/friendships")]
[Authorize]
public class FriendshipController : ControllerBase
{
    private readonly FriendshipService _friendships;
    private readonly UserService _users;
    private readonly FriendRecommendationService _friendRecommendation;
    private readonly ArtistService _artists;
    private const int MaxNamesPerRecommendation = 4;

    private async Task<List<string>> GetUsernamesAsync(List<long> userIds)
    {
        var names = new List<string>();

        foreach (var id in userIds.Take(MaxNamesPerRecommendation))
        {
            var user = await _users.GetAsync(id);

            if (user is not null)
                names.Add(user.Username);
        }

        return names;
    }
    private async Task<List<string>> GetArtistNamesAsync(List<long> artistIds)
    {
        var names = new List<string>();

        foreach (var id in artistIds.Take(MaxNamesPerRecommendation))
        {
            var artist = await _artists.GetAsync(id);

            if (artist is not null)
                names.Add(artist.Name);
        }

        return names;
    }

    public FriendshipController(FriendshipService friendships,UserService users, FriendRecommendationService friendReccomendation, ArtistService artists)
    {
        _friendships = friendships;
        _users = users;
        _friendRecommendation = friendReccomendation;
        _artists = artists;
    }

    public record SendRequestDto(long ReceiverId);

    private bool TryGetCurrentUserId(out long userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(value, out userId);
    }

    private async Task<List<UserResponse>> GetUserResponsesAsync(List<long> userIds)
    {
        var result = new List<UserResponse>();

        foreach (var id in userIds)
        {
            var user = await _users.GetAsync(id);

            if (user is null)
                continue;

            result.Add(new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            });
        }

        return result;
    }

    [HttpPost("requests")]
    public async Task<IActionResult> SendRequest([FromBody] SendRequestDto request)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        if (await _users.GetAsync(request.ReceiverId) is null)
            return NotFound("Korisnik ne postoji");

        var result = await _friendships.SendFriendRequestAsync(
            userId, request.ReceiverId);

        if (!result)
            return BadRequest("Zahtev nije moguce poslati");

        return Ok();
    }

    [HttpPost("requests/{senderId:long}/accept")]
    public async Task<IActionResult> AcceptRequest(long senderId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await _friendships.AcceptFriendRequestAsync(
            senderId, userId);

        if (!result)
            return NotFound("Zahtev za prijateljstvo nije pronadjen");

        return Ok();
    }

    [HttpDelete("requests/{senderId:long}")]
    public async Task<IActionResult> RejectRequest(long senderId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await _friendships.RejectFriendRequestAsync(senderId, userId);

        if (!result)
            return NotFound("Zahtev za prijateljstvo nije pronadjen");

        return NoContent();
    }

    [HttpGet("friends")]
    public async Task<IActionResult> GetFriends()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var friendIds = await _friendships.GetFriendIdsAsync(userId);
        var friends = await GetUserResponsesAsync(friendIds);

        return Ok(friends);
    }

    [HttpDelete("friends/{friendId:long}")]
    public async Task<IActionResult> RemoveFriend(long friendId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await _friendships.RemoveFriendAsync(
            userId, friendId);

        if (!result)
            return NotFound("Prijateljstvo nije pronađeno.");

        return NoContent();
    }

    [HttpGet("mutual/{otherUserId:long}")]
    public async Task<IActionResult> GetMutualFriends(long otherUserId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        if (await _users.GetAsync(otherUserId) is null)
            return NotFound("Korisnik ne postoji.");

        var mutualIds = await _friendships.GetMutualFriendsAsync(
            userId, otherUserId);

        var mutualFriends = await GetUserResponsesAsync(mutualIds);

        return Ok(mutualFriends);
    }

    [HttpGet("recommendations")]
    public async Task<IActionResult> GetFriendRecommendations([FromQuery] int limit = 10)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        limit = Math.Clamp(limit, 1, 50);

        var recommendations = await _friendRecommendation.GetRecommendationsAsync(userId, limit);

        var result = new List<FriendRecommendationResponse>();

        foreach (var recommendation in recommendations)
        {
            var user = await _users.GetAsync(recommendation.Id);

            if (user is null)
                continue;

            result.Add(new FriendRecommendationResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                MutualFriendsCount = recommendation.MutualFriendsCount,
                MutualFriendNames = await GetUsernamesAsync(recommendation.MutualFriendIds),
                SharedArtistsCount = recommendation.SharedArtistsCount,
                SharedArtistNames = await GetArtistNamesAsync(recommendation.SharedArtistIds),
                SharedSongs = recommendation.SharedSongs,
                Score = recommendation.Score
            });
        }

        return Ok(result);
    }

    [HttpGet("requests/received")]
    public async Task<IActionResult> GetReceivedRequests()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var senderIds =await _friendships.GetReceivedRequestsAsync(userId);

        var senders = await GetUserResponsesAsync(senderIds);

        return Ok(senders);
    }

    [HttpGet("requests/sent")]
    public async Task<IActionResult> GetSentRequests()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var receiverIds = await _friendships.GetSentRequestsAsync(userId);

        var receivers = await GetUserResponsesAsync(receiverIds);

        return Ok(receivers);
    }

    [HttpDelete("requests/sent/{receiverId:long}")]
    public async Task<IActionResult> CancelSentRequest(long receiverId)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized();

        var result = await _friendships.CancelFriendRequestAsync(userId, receiverId);

        if (!result)
            return NotFound("Poslati zahtev nije pronadjen");

        return NoContent();
    }
}