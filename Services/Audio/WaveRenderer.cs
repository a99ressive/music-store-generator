using System.Text;

namespace MusicStoreGenerator.Services.Audio;

public static class WaveRenderer
{
    public static byte[] Render(List<int> notes)
    {
        int sampleRate = 44100;
        double durationSeconds = 5.0;
        int totalSamples = (int)(sampleRate * durationSeconds);

        var buffer = new byte[44 + totalSamples * 2];
        WriteHeader(buffer, totalSamples, sampleRate);

        int samplesPerNote = totalSamples / notes.Count;

        for (int i = 0; i < totalSamples; i++)
        {
            int noteIndex = i / samplesPerNote;
            if (noteIndex >= notes.Count)
                noteIndex = notes.Count - 1;

            double freq = 440.0 * Math.Pow(2, (notes[noteIndex] - 69) / 12.0);
            double t = (double)i / sampleRate;

            double value = Math.Sin(2 * Math.PI * freq * t) * 0.4;
            short sample = (short)(value * short.MaxValue);

            int byteIndex = 44 + i * 2;
            buffer[byteIndex] = (byte)(sample & 0xff);
            buffer[byteIndex + 1] = (byte)((sample >> 8) & 0xff);
        }

        return buffer;
    }

    private static void WriteHeader(byte[] buffer, int totalSamples, int sampleRate)
    {
        int byteRate = sampleRate * 2;
        int dataSize = totalSamples * 2;
        int chunkSize = 36 + dataSize;

        Encoding.ASCII.GetBytes("RIFF").CopyTo(buffer, 0);
        BitConverter.GetBytes(chunkSize).CopyTo(buffer, 4);
        Encoding.ASCII.GetBytes("WAVE").CopyTo(buffer, 8);
        Encoding.ASCII.GetBytes("fmt ").CopyTo(buffer, 12);
        BitConverter.GetBytes(16).CopyTo(buffer, 16);
        BitConverter.GetBytes((short)1).CopyTo(buffer, 20);
        BitConverter.GetBytes((short)1).CopyTo(buffer, 22);
        BitConverter.GetBytes(sampleRate).CopyTo(buffer, 24);
        BitConverter.GetBytes(byteRate).CopyTo(buffer, 28);
        BitConverter.GetBytes((short)2).CopyTo(buffer, 32);
        BitConverter.GetBytes((short)16).CopyTo(buffer, 34);
        Encoding.ASCII.GetBytes("data").CopyTo(buffer, 36);
        BitConverter.GetBytes(dataSize).CopyTo(buffer, 40);
    }
}
