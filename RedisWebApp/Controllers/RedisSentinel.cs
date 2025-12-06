using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace RedisWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RedisSentinelController : ControllerBase
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    private readonly IDatabase _database;

    public RedisSentinelController(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
        _database = connectionMultiplexer.GetDatabase();
    }

    /// <summary>
    /// Basit test için değer okuma
    /// </summary>
    [HttpGet("get/{key}")]
    public IActionResult Get(string key)
    {
        var value = _database.StringGet(key);
        if (value.IsNullOrEmpty)
            return NotFound($"Key '{key}' bulunamadı");
        
        return Ok(new { key, value = value.ToString() });
    }

    /// <summary>
    /// Değer yazma
    /// </summary>
    [HttpPost("set")]
    public IActionResult Set([FromBody] SetValueRequest request)
    {
        _database.StringSet(request.Key, request.Value);
        return Ok(new { message = "Değer başarıyla kaydedildi", key = request.Key });
    }

    /// <summary>
    /// Bağlı sunucu bilgilerini getir
    /// </summary>
    [HttpGet("server-info")]
    public IActionResult GetServerInfo()
    {
        var endpoints = _connectionMultiplexer.GetEndPoints();
        var serverInfoList = new List<object>();

        foreach (var endpoint in endpoints)
        {
            var server = _connectionMultiplexer.GetServer(endpoint);
            serverInfoList.Add(new
            {
                endpoint = endpoint.ToString(),
                isConnected = server.IsConnected,
                isReplica = server.IsReplica,
                serverType = server.ServerType.ToString()
            });
        }

        return Ok(new
        {
            configuration = _connectionMultiplexer.Configuration,
            clientName = _connectionMultiplexer.ClientName,
            isConnected = _connectionMultiplexer.IsConnected,
            servers = serverInfoList
        });
    }

    /// <summary>
    /// Master sunucuyu getir
    /// </summary>
    [HttpGet("master-endpoint")]
    public IActionResult GetMasterEndpoint()
    {
        var endpoints = _connectionMultiplexer.GetEndPoints();
        
        foreach (var endpoint in endpoints)
        {
            var server = _connectionMultiplexer.GetServer(endpoint);
            if (server.IsConnected && !server.IsReplica)
            {
                return Ok(new
                {
                    masterEndpoint = endpoint.ToString(),
                    serverType = server.ServerType.ToString()
                });
            }
        }

        return NotFound("Master sunucu bulunamadı");
    }

    /// <summary>
    /// Failover test - Master'a yazıp okuma yap
    /// </summary>
    [HttpPost("failover-test")]
    public async Task<IActionResult> FailoverTest()
    {
        var testKey = $"failover-test-{Guid.NewGuid()}";
        var testValue = DateTime.UtcNow.ToString("O");
        
        // Yazma işlemi
        await _database.StringSetAsync(testKey, testValue);
        
        // Okuma işlemi
        var readValue = await _database.StringGetAsync(testKey);
        
        // Temizlik
        await _database.KeyDeleteAsync(testKey);
        
        var endpoints = _connectionMultiplexer.GetEndPoints();
        var masterEndpoint = endpoints
            .Select(e => _connectionMultiplexer.GetServer(e))
            .FirstOrDefault(s => s.IsConnected && !s.IsReplica)?
            .EndPoint.ToString();

        return Ok(new
        {
            success = readValue == testValue,
            writtenValue = testValue,
            readValue = readValue.ToString(),
            currentMaster = masterEndpoint,
            timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Bağlantı durumunu kontrol et
    /// </summary>
    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        try
        {
            var ping = _database.Ping();
            return Ok(new
            {
                status = "Healthy",
                isConnected = _connectionMultiplexer.IsConnected,
                pingMs = ping.TotalMilliseconds
            });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new
            {
                status = "Unhealthy",
                isConnected = _connectionMultiplexer.IsConnected,
                error = ex.Message
            });
        }
    }
}

public class SetValueRequest
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}