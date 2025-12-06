using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace RedisWebApp.Controllers;
[ApiController]
[Route("api/[controller]")]
public class RedisClusterController : ControllerBase
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    public RedisClusterController(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
    }
}