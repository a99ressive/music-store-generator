using Melanchall.DryWetMidi.Core;
using Melanchall.DryWetMidi.Common;

namespace MusicStoreGenerator.Services.Audio;

public static class MidiMusicBuilder
{
    public static List<int> BuildNotes(long seed, int index)
    {
        long combined = SeedHelper.Combine(seed, "audio", index);
        var rng = new Random((int)(combined & 0x7FFFFFFF));

        var notes = new List<int>();

        int root = rng.Next(60, 72);

        for (int i = 0; i < 8; i++)
        {
            notes.Add(root + rng.Next(-5, 5));
        }

        return notes;
    }
}
