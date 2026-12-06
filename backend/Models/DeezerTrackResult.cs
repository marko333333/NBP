namespace nbp.Core.Models;
public record DeezerTrackResult(long DeezerId, string Title, long DeezerArtistId, string ArtistName, string Album, string CoverUrl, int DurationSeconds);