using MusicStoreGenerator.Services.Audio;

namespace MusicStoreGenerator.Services;

public static class AudioGenerator
{
    public static byte[] Generate(long seed, int index)
    {
        var notes = MidiMusicBuilder.BuildNotes(seed, index);
        return WaveRenderer.Render(notes);
    }
}
