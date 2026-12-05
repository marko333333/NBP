var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRedis(builder.Configuration);
builder.Services.AddSingleton<PlaylistService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<ArtistService>();
builder.Services.AddSingleton<SongService>();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();