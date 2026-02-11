using System.Text;

namespace MusicStoreGenerator.Services;

public static class CoverGenerator
{
    public static string Generate(long seed, int index, string title, string artist)
    {
        var colorSeed = SeedHelper.Combine(seed, "cover", index);
        var rng = new Random(colorSeed);

        string bg = $"rgb({rng.Next(50, 200)},{rng.Next(50, 200)},{rng.Next(50, 200)})";
        string fg = "white";

        var svg = $@"
        <svg xmlns='http://www.w3.org/2000/svg' width='300' height='300'>
          <rect width='100%' height='100%' fill='{bg}'/>
          <text x='50%' y='40%' dominant-baseline='middle' text-anchor='middle'
                fill='{fg}' font-size='18' font-family='Arial'>{Escape(title)}</text>
          <text x='50%' y='60%' dominant-baseline='middle' text-anchor='middle'
                fill='{fg}' font-size='14' font-family='Arial'>{Escape(artist)}</text>
        </svg>";

        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(svg));
        return $"data:image/svg+xml;base64,{base64}";
    }

    private static string Escape(string text)
        => System.Security.SecurityElement.Escape(text);
}
