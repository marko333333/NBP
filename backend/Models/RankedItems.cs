namespace nbp.Core.Models;

public record RankedSong(int Rank, Song Song, long Plays);
public record RankedArtist(int Rank, Artist Artist, long Plays);