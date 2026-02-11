using Microsoft.AspNetCore.Mvc;
using MusicStoreGenerator.Services;

namespace MusicStoreGenerator.Controllers;

[ApiController]
[Route("api/songs")]
public sealed class SongsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get(
        int page = 1,
        int pageSize = 20,
        long seed = 1,
        string locale = "en",
        double likes = 0)
    {
        var generator = new SongGenerator();

        var data = generator.GeneratePage(
            page,
            pageSize,
            seed,
            locale,
            likes
        );

        return Ok(data);
    }
}
