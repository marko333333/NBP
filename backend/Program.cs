
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRedis(builder.Configuration);
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddSingleton<PlaylistService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<ArtistService>();
builder.Services.AddSingleton<SongService>();
builder.Services.AddSingleton<ListeningServices>();
builder.Services.AddSingleton<RankingService>();
builder.Services.AddDeezer();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseFrontendCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();