var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRedis(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddSingleton<PlaylistService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<ArtistService>();
builder.Services.AddSingleton<SongService>();
builder.Services.AddDeezer();
builder.Services.AddControllers();
builder.Services.AddSingleton<ArtistService>();

var app = builder.Build();
app.UseFrontendCors();
app.MapControllers();
app.Run();