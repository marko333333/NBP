using Microsoft.AspNetCore.Identity;

public class UserService
{
    private readonly IDatabase _db;

    //lozinku pretvaramo u hash, da ne bi bila u bazi u plain textu
    private readonly PasswordHasher<User> _passwordHasher = new();
     public UserService(IDatabase db)
    {
        _db = db;
    }
    private static HashEntry[] ToHash(User user)
    {
        return new HashEntry[]
        {
            new("id", user.Id),
            new("username", user.Username),
            new("email", user.Email),
            new("passwordHash", user.PasswordHash)
        };
    }

    private static User? FromHash(HashEntry[] h)
    {
        if(h.Length==0) return null;

        var d=h.ToDictionary(
            e=>(string)e.Name!,
            e=>(string)e.Value!
        
        );
        return new User
        {
            Id=long.Parse(d["id"]),
            Username=d["username"],
            Email=d["email"],
            PasswordHash=d["passwordHash"]
        };
    }

    public async Task<User?> CreateAsync(string username, string email, string password)
    {
        if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        username = username.Trim();
        email = email.Trim();

        var existingUserByUsername = await _db.StringGetAsync(RedisKeys.UserByUsername(username));
        if (existingUserByUsername.HasValue)
        {
            return null; // Username vec postoji
        }

        var existingUserByEmail = await _db.StringGetAsync(RedisKeys.UserByEmail(email));
        if (existingUserByEmail.HasValue)
        {
            return null; // Email vec postoji
        }

        var id = await _db.StringIncrementAsync(RedisKeys.NextId("user"));
        var user = new User
        {
            Id = id,
            Username = username,
            Email = email,
            
        };


        user.PasswordHash = _passwordHasher.HashPassword(user, password);
        await _db.HashSetAsync(RedisKeys.User(id), ToHash(user));
        await _db.SetAddAsync(RedisKeys.Users, id); // dodajemo ID korisnika u set svih korisnika

        await _db.StringSetAsync(RedisKeys.UserByUsername(username), id); // mapiranje username -> userId
        await _db.StringSetAsync(RedisKeys.UserByEmail(email), id); // mapiranje email -> userId

        return user;
    }

    public async Task<User?> GetAsync(long id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.User(id));
        return FromHash(hash);
    }

    public async Task<List<User>> GetAllAsync()
    {
        var userIds = await _db.SetMembersAsync(RedisKeys.Users);
        var users = new List<User>();

        foreach (var userId in userIds)
        {
            var user = await GetAsync((long)userId);
            if (user != null)
            {
                users.Add(user);
            }
        }

        return users;
    }

    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return null;
        }
        username = username.Trim();
        
        // pronalazimo ID korisnika na osnovu username-a
        var userId = await _db.StringGetAsync(RedisKeys.UserByUsername(username));

        if (!userId.HasValue)
        {
            return null;
        }

        // ucitavamo korisnika iz baze
        var user = await GetAsync((long)userId);

        if (user == null)
        {
            return null;
        }

        // proveravamo unetu lozinku
        var result = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash,password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        // ako je potreban novi hash, azuriramo ga
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            await _db.HashSetAsync(RedisKeys.User(user.Id),"passwordHash",user.PasswordHash);
        }

        return user;
    }

    
    public async Task<bool> UpdatePasswordAsync(long userId, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword))
            return false;

        var user = await GetAsync(userId);

        if (user == null)
            return false;

        var newHash = _passwordHasher.HashPassword(user, newPassword);

        await _db.HashSetAsync(RedisKeys.User(userId),"passwordHash",newHash);

        return true;
    }


    public async Task<bool> UpdateProfileAsync(long userId, string? newUsername, string? newEmail)
    {
        var user = await GetAsync(userId);

        if (user == null)
            return false;

        if (newUsername == null && newEmail == null)
            return false;

        if (newUsername != null && string.IsNullOrWhiteSpace(newUsername))
            return false;

        if (newEmail != null && string.IsNullOrWhiteSpace(newEmail))
            return false;

        newUsername = newUsername?.Trim();
        newEmail = newEmail?.Trim();

        //proveravamo da li se username zaista menja
        bool usernameChanged = newUsername != null && !string.Equals(user.Username, newUsername, StringComparison.Ordinal);

        //proveravamo da li se email zaista menja
        bool emailChanged = newEmail != null && !string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase);

        // PRVO PROVERAVAMO USERNAME
        if (usernameChanged)
        {
            var existingUserByUsername = await _db.StringGetAsync(
                RedisKeys.UserByUsername(newUsername!));

            if (existingUserByUsername.HasValue &&
                (long)existingUserByUsername != userId)
            {
                return false;
            }
        }

        if (emailChanged)
        {
            var existingUserByEmail = await _db.StringGetAsync(
                RedisKeys.UserByEmail(newEmail!));

            if (existingUserByEmail.HasValue &&
                (long)existingUserByEmail != userId)
            {
                return false;
            }
        }

        var updates = new List<HashEntry>();

        // TEK SADA MENJAMO PODATKE
        if (usernameChanged)
        {
            await _db.KeyDeleteAsync(RedisKeys.UserByUsername(user.Username));

            user.Username = newUsername!;

            await _db.StringSetAsync(RedisKeys.UserByUsername(user.Username), userId);

            updates.Add(new HashEntry("username", user.Username));
        }

        if (emailChanged)
        {
            await _db.KeyDeleteAsync(RedisKeys.UserByEmail(user.Email));

            user.Email = newEmail!;

            await _db.StringSetAsync(RedisKeys.UserByEmail(user.Email), userId);

            updates.Add(new HashEntry("email", user.Email));
        }

        if (updates.Count > 0)
        {
            await _db.HashSetAsync(RedisKeys.User(userId), updates.ToArray());
        }

        return true;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var user = await GetAsync(id);

        if (user == null)
            return false;

        //brisemo indekse username-a i email-a.
        await _db.KeyDeleteAsync(RedisKeys.UserByUsername(user.Username));
        await _db.KeyDeleteAsync(RedisKeys.UserByEmail(user.Email));

        //brisemo korisnika i njegov ID iz skupa svih korisnika.
        await _db.KeyDeleteAsync(RedisKeys.User(id));
        await _db.SetRemoveAsync(RedisKeys.Users, id);

        return true;
    }

    //pretrazivanje korisnika, kako bismo im poslali zahtev
    public async Task<List<User>> SearchAsync(string query, long currentUserId)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<User>();

        var users = await GetAllAsync();

        return users
            .Where(user =>
                user.Id != currentUserId &&
                user.Username.Contains(query.Trim(),StringComparison.OrdinalIgnoreCase))
            .OrderBy(user => user.Username)
            .Take(20)
            .ToList();
    }


}