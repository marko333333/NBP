using System.Data;
using Neo4jClient;
using Neo4jClient.Cypher;

public class FriendshipService
{
    private readonly IGraphClient _graphClient;

    public FriendshipService(IGraphClient graphClient)
    {
        _graphClient=graphClient;
    }

    public async Task<bool> SendFriendRequestAsync(long senderId,long receiverId)
    {
        //korisnik ne moze sam sebi da posalje zahtev
        if(senderId == receiverId)
            return false;
        var result=await _graphClient.Cypher
                .Merge("(sender:User {userId: $senderId})")
                .WithParam("senderId",senderId)
                .Merge("(receiver:User {userId:$receiverId})")
                .WithParam("receiverId",receiverId)
                //zadrzavamo oba cvora za naredne provere
                .With("sender,receiver")
                //zahtev je dozvoljen samo ako korisnici nisu vec prijatelji
                //i ne postoji zahtev ni u jednom smeru
                .Where(
                    "NOT (sender)-[:FRIENDS_WITH]-(receiver)"+
                    "AND NOT (sender)-[:SENT_REQUEST]->(receiver)" +
                    "AND NOT (receiver)-[:SENT_REQUEST]->(sender)"
                )
                //kreiramo usmerenu vezu koja predstavlja zahtev
            .Create("(sender)-[request:SENT_REQUEST { sentAt:$sentAt}]->(receiver)")
            .WithParam("sentAt",DateTime.UtcNow.ToString("O"))
            //vracamo inf da li je zahtev kreiran
            .Return(() => new
            {
                Created=Return.As<bool>("count(request)>0")
            })
            .ResultsAsync;

            //proverava da li kolekcija sadrzi bar jedan element
           // return result.Any();
           return result.Single().Created; 
    }

    public async Task<bool> AcceptFriendRequestAsync(long senderId,long receiverId)
    {
        var result=await _graphClient.Cypher
                .Match("(sender:User {userId: $senderId})-[request:SENT_REQUEST]->(receiver:User {userId: $receiverId})")
                .WithParam("senderId",senderId)
                .WithParam("receiverId",receiverId)
                .Delete("request")
                .Merge("(sender)-[:FRIENDS_WITH]-(receiver)")
                .Return(()=> new
                {
                    Accepted=Return.As<bool>("count(*)>0")
                })
                .ResultsAsync;

        //return result.Any();
        return result.Single().Accepted;
    }

    public async Task<bool> RejectFriendRequestAsync(long senderId,long receiverId)
    {
        var result=await _graphClient.Cypher
                .Match("(sender:User {userId:$senderId})-[request:SENT_REQUEST]->(receiver:User {userId: $receiverId})")
                .WithParam("senderId",senderId)
                .WithParam("receiverId",receiverId)
                .Delete("request")
                .Return(()=> new
                {
                    Rejected=Return.As<bool>("count(request)>0")
                })
                .ResultsAsync;
        
        //return result.Any();
        return result.Single().Rejected;
    }

    public async Task<List<long>> GetFriendIdsAsync(long userId)
    {
        var result=await _graphClient.Cypher
            .Match("(user:User {userId: $userId})-[:FRIENDS_WITH]-(friend:User)")
            .WithParam("userId",userId)
            .With("DISTINCT friend")
            .Return(()=> new
            {
                FriendId=Return.As<long>("friend.userId")
            })
            .ResultsAsync;
        return result.Select(x=>x.FriendId).ToList();
    }

    public async Task<bool> RemoveFriendAsync(long userId, long friendId)
    {
        var result=await _graphClient.Cypher
                .Match("(user:User {userId: $userId})-[friendship:FRIENDS_WITH]-(friend: User {userId: $friendId})")
                .WithParam("userId",userId)
                .WithParam("friendId",friendId)
                .Delete("friendship")
                .Return(() => new
                {
                    Removed=Return.As<bool>("count(friendship)>0")
                })
                .ResultsAsync;
            //return result.Any();
            return result.Single().Removed;
    }

    public async Task<List<long>> GetMutualFriendsAsync(long userId1, long userId2)
    {
        var result = await _graphClient.Cypher
            .Match("(user1:User {userId: $userId1})-[:FRIENDS_WITH]-(mutual:User)-[:FRIENDS_WITH]-(user2:User {userId: $userId2})")
            .WithParam("userId1", userId1)
            .WithParam("userId2", userId2)
            .Where("mutual.userId <> $userId1 AND mutual.userId <> $userId2")
            .With("DISTINCT mutual")
            .Return(() => new
            {
                MutualFriendId = Return.As<long>("mutual.userId")
            })
            .ResultsAsync;

        return result.Select(x => x.MutualFriendId).ToList();
    }

    public async Task<List<long>> GetFriendRecommendationsAsync(long userId)
    {
        var result = await _graphClient.Cypher
            .Match("(user:User {userId: $userId})-[:FRIENDS_WITH]-(mutual:User)-[:FRIENDS_WITH]-(recommended:User)")
            .WithParam("userId", userId)
            .Where(
                "recommended.userId <> $userId " +
                "AND NOT (user)-[:FRIENDS_WITH]-(recommended) " +
                "AND NOT (user)-[:SENT_REQUEST]->(recommended) " +
                "AND NOT (recommended)-[:SENT_REQUEST]->(user)"
            )
            .With("DISTINCT recommended")
            .Return(() => new
            {
                RecommendedId = Return.As<long>("recommended.userId")
            })
            .ResultsAsync;

        return result.Select(x => x.RecommendedId).ToList();
    }

    //pronalazi sve korisnike koji su poslali zahtev trenutno ulogovanom korisniku
    public async Task<List<long>> GetReceivedRequestsAsync(long userId)
    {
        var result = await _graphClient.Cypher
            .Match("(sender:User)-[:SENT_REQUEST]->(receiver:User {userId: $userId})")
            .WithParam("userId", userId)
            .Return(() => new
            {
                SenderId = Return.As<long>("sender.userId")
            })
            .ResultsAsync;

        return result.Select(x => x.SenderId).ToList();
    }

    public async Task<List<long>> GetSentRequestsAsync(long userId)
    {
        var result = await _graphClient.Cypher
            .Match("(sender:User {userId: $userId})-[:SENT_REQUEST]->(receiver:User)")
            .WithParam("userId", userId)
            .Return(() => new
            {
                ReceiverId = Return.As<long>("receiver.userId")
            })
            .ResultsAsync;

        return result.Select(x => x.ReceiverId).ToList();
    }

    public async Task<bool> CancelFriendRequestAsync(long senderId, long receiverId)
    {
        var result = await _graphClient.Cypher
            .Match("(sender:User {userId: $senderId})-[request:SENT_REQUEST]->(receiver:User {userId: $receiverId})")
            .WithParam("senderId", senderId)
            .WithParam("receiverId", receiverId)
            .Delete("request")
            .Return(() => new
            {
                Cancelled = Return.As<bool>("count(request) > 0")
            })
            .ResultsAsync;

        //return result.Any();
        return result.Single().Cancelled;
    }
}