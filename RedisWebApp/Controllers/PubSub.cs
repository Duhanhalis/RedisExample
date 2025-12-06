using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace RedisWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PubSubController : ControllerBase
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    public PubSubController(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
    }
    [HttpGet("PubSub/subscribe")]
    public IActionResult Subscribe(string channel)
    {
        _connectionMultiplexer.GetSubscriber().Subscribe(channel, (channel, message) =>
        {
            Console.WriteLine(message);
        });
        return Ok(new { message = "Abone oldu" });
    }
    [HttpPost("PubSub/publish")]
    public IActionResult Publish(string channel, string message)
    {
        _connectionMultiplexer.GetSubscriber().Publish(channel, message);
        return Ok(new { message = "Yayınlandı! Channel: " + channel + " Message: " + message });
    }
    [HttpGet("PubSub/unsubscribe")]
    public IActionResult Unsubscribe(string channel)
    {
        _connectionMultiplexer.GetSubscriber().Unsubscribe(channel);
        return Ok(new { message = "Abonelik kaldırıldı! Channel: " + channel });
    }
    [HttpPost("PubSub/publish-all")]
    public IActionResult PublishAll(string message)
    {
        _connectionMultiplexer.GetSubscriber().Publish("all", message);
        return Ok(new { message = "Yayınlandı! Channel: all Message: " + message });
    }
    [HttpGet("PubSub/subscribe-all")]
    public IActionResult SubscribeAll()
    {
        _connectionMultiplexer.GetSubscriber().Subscribe("all", (channel, message) =>
        {
            Console.WriteLine(message);
        });
        return Ok(new { message = "Abone oldu! Channel: all" });
    }
    [HttpGet("PubSub/unsubscribe-all")]
    public IActionResult UnsubscribeAll()
    {
        _connectionMultiplexer.GetSubscriber().Unsubscribe("all");
        return Ok(new { message = "Abonelik kaldırıldı! Channel: all" });
    }

}