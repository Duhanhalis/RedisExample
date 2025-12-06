using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace RedisWebApp.Controllers;
[ApiController]
[Route("api/[controller]")]
public class InMemoryCacheController : ControllerBase
{
    private readonly IMemoryCache _memoryCache;
    public InMemoryCacheController(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }
    [HttpGet("InMemoryCache/get")]
    public IActionResult Get(string key)
    {
        var value = _memoryCache.Get(key);
        return Ok(value);
    }
    [HttpPost("InMemoryCache/set")]
    public IActionResult Set(string key, string value)
    {
     return Ok( _memoryCache.Set(key, value));
    }
    [HttpDelete("InMemoryCache/delete")]
    public IActionResult Delete(string key)
    {
        _memoryCache.Remove(key);
        return Ok(new
        {
            message = "Silindi! Key: " + key
        });
    }
}