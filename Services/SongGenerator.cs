using Bogus;
using MusicStoreGenerator.Models;

namespace MusicStoreGenerator.Services;

public sealed class SongGenerator
{
    public IReadOnlyList<SongDto> GeneratePage(
        int page,
        int pageSize,
        long userSeed,
        string locale,
        double avgLikes)
    {
        var result = new List<SongDto>(pageSize);

        for (int i = 0; i < pageSize; i++)
        {
            int index = (page - 1) * pageSize + i + 1;

            int contentSeed = SeedHelper.Combine(userSeed, locale, index);
            int likesSeed = SeedHelper.Combine(userSeed, "likes", index);

            Randomizer.Seed = new Random(contentSeed);
            var faker = new Faker(locale);

            var likesRng = new Random(likesSeed);

            string songTitle = faker.Random.Bool(0.5f)
                ? faker.Company.CompanyName()
                : faker.Random.Words(faker.Random.Int(2, 4));

            string artistName = faker.Random.Bool(0.5f)
                ? faker.Name.FullName()
                : faker.Company.CompanyName();

            string albumName = faker.Random.Bool(0.3f)
                ? "Single"
                : faker.Random.Words(faker.Random.Int(2, 3));

            string genre = faker.Random.Word();

            string review = faker.Random.Words(faker.Random.Int(6, 14));

            var song = new SongDto
            {
                Index = index,
                Title = songTitle,
                Artist = artistName,
                Album = albumName,
                Genre = genre,
                Likes = LikesGenerator.Generate(avgLikes, likesRng),
                Review = review,
                CoverUrl = CoverGenerator.Generate(userSeed, index, songTitle, artistName)
            };

            result.Add(song);
        }

        return result;
    }
}
