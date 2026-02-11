namespace MusicStoreGenerator.Models;

public sealed class SongDto
{
    public int Index { get; init; }
    public string Title { get; init; } = default!;
    public string Artist { get; init; } = default!;
    public string Album { get; init; } = default!;
    public string Genre { get; init; } = default!;
    public int Likes { get; init; }
    public string Review { get; init; } = default!;
    public string CoverUrl { get; init; } = default!;
}
