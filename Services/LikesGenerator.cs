namespace MusicStoreGenerator.Services;

public static class LikesGenerator
{
    public static int Generate(double average, Random rng)
    {
        if (average < 0 || average > 10)
            throw new ArgumentOutOfRangeException(nameof(average));

        var baseLikes = (int)Math.Floor(average);
        var fraction = average - baseLikes;

        return rng.NextDouble() < fraction
            ? baseLikes + 1
            : baseLikes;
    }
}
