using Microsoft.AspNetCore.Mvc;
using MusicStoreGenerator.Services;

namespace MusicStoreGenerator.Controllers;

[ApiController]
[Route("api/audio")]
public class AudioController : ControllerBase
{
    [HttpGet]
    public IActionResult Get(long seed, int index)
    {
        var audio = AudioGenerator.Generate(seed, index);
        return File(audio, "audio/wav");
    }
}
