using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
namespace RedisWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RedisController : ControllerBase
{
    private readonly IDatabase _redisClient;
    private readonly IConnectionMultiplexer _connectionMultiplexer;

    public RedisController(IDatabase redisClient, IConnectionMultiplexer connectionMultiplexer)
    {
        _redisClient = redisClient;
        _connectionMultiplexer = connectionMultiplexer;
    }
    #region String
    [HttpGet("String/string-get")]
    public IActionResult StringGet(string key)
    {
        var value = _redisClient.StringGet(key);
        return Ok(new
        {
            value = value.ToString(),
            message = "Hello World"
        });
    }
    [HttpPost("String/string-set")]
    public IActionResult StringSet(string key, string value)
    {
        _redisClient.StringSet(key, value);
        return Ok(new
        {
            message = "Set Edildi! Key: " + key + " Value: " + value
        });
    }
    [HttpGet("String/string-get-all")]
    public async Task<IActionResult> StringGetAll()
    {
        var server = _connectionMultiplexer.GetServer(_connectionMultiplexer.GetEndPoints().First());
        var keys = server.Keys(pattern: "*").ToList();

        var result = new List<object>();
        foreach (var key in keys)
        {
            var value = await _redisClient.StringGetAsync(key);
            result.Add(new
            {
                key = key.ToString(),
                value = value.ToString()
            });
        }

        return Ok(new
        {
            keys = result,
            count = result.Count,
            message = "Tüm Keyler"
        });
    }
    [HttpDelete("String/string-delete")]
    public async Task<IActionResult> StringDelete(string key)
    {
        await _redisClient.KeyDeleteAsync(key);
        return Ok(new
        {
            message = "Silindi! Key: " + key
        });
    }
    [HttpPost("String/string-number-increment")]
    public async Task<IActionResult> StringNumberIncrement(string key)
    {
        var oldValue = await _redisClient.StringGetAsync(key);
        var newValue = await _redisClient.StringIncrementAsync(key);
        return Ok(new
        {
            oldValue = oldValue.ToString(),
            newValue = newValue.ToString(),
            message = "Arttırıldı! Key: " + key
        });
    }
    [HttpPost("String/string-number-decrement")]
    public async Task<IActionResult> StringNumberDecrement(string key)
    {
        var oldValue = await _redisClient.StringGetAsync(key);
        var newValue = await _redisClient.StringDecrementAsync(key);
        return Ok(new
        {
            oldValue = oldValue.ToString(),
            newValue = newValue.ToString(),
            message = "Azaltıldı! Key: " + key
        });
    }
    [HttpPost("String/string-append")]
    public async Task<IActionResult> StringAppend(string key, string value)
    {
        var oldValue = await _redisClient.StringGetAsync(key);
        var newValue = await _redisClient.StringAppendAsync(key, value);
        return Ok(new
        {
            oldValue = oldValue.ToString(),
            newValue = newValue.ToString(),
            message = "Eklendi! Key: " + key
        });
    }
    #endregion
    #region List
    [HttpPost("List/list-push")]
    public async Task<IActionResult> ListPush(string key, string value)
    {
        await _redisClient.ListRightPushAsync(key, value);
        return Ok(new
        {
            message = "Eklendi! Key: " + key
        });
    }
    [HttpGet("List/list-get")]
    public async Task<IActionResult> ListGet(string key)
    {
        var value = await _redisClient.ListGetByIndexAsync(key, 0);
        return Ok(new
        {
            value = value.ToString(),
            message = "Liste Getirildi! Key: " + key
        });
    }
    [HttpDelete("List/list-delete")]
    public async Task<IActionResult> ListDelete(string key)
    {
        await _redisClient.ListRightPopAsync(key);
        return Ok(new
        {
            message = "Silindi! Key: " + key
        });
    }
    [HttpPost("List/list-push-left")]
    public async Task<IActionResult> ListPushLeft(string key, string value)

    {
        await _redisClient.ListLeftPopAsync(key);
        return Ok(new
        {
            message = "Silindi! Key: " + key
        });
    }
    [HttpGet("List/list-get-all")]
    public async Task<IActionResult> ListGetAll(string key)
    {
        var values = await _redisClient.ListRangeAsync(key, 0, -1);
        return Ok(new
        {
            values = values.ToString(),
            message = "Liste Getirildi! Key: " + key
        });
    }

    #endregion
    #region Set
    [HttpPost("Set/set-add")]
    public async Task<IActionResult> SetAdd(string key, string value)
    {
        await _redisClient.SetAddAsync(key, value);
        return Ok(new
        {
            message = "Eklendi! Key: " + key
        });
    }
    [HttpGet("Set/set-get")]
    public async Task<IActionResult> SetGet(string key)
    {
        var values = await _redisClient.SetMembersAsync(key);
        return Ok(new
        {
            values = values.Select(x => x.ToString()),
            message = "Set Getirildi! Key: " + key
        });
    }
    [HttpDelete("Set/set-delete")]
    public async Task<IActionResult> SetDelete(string key, string value)
    {
        await _redisClient.SetRemoveAsync(key, value);
        return Ok(new
        {
            message = "Silindi! Key: " + key
        });
    }
    [HttpGet("Set/set-intersect")]
    public async Task<IActionResult> SetIntersect(string key, string key2)
    {
        // A ve B setlerinin kesişimi
        var values = await _redisClient.SetCombineAsync(SetOperation.Intersect, key, key2);
        return Ok(new
        {
            values = values.Select(x => x.ToString()),
            message = "Set Getirildi! Key: " + key
        });
    }
    [HttpGet("Set/set-union")]
    public async Task<IActionResult> SetUnion(string key, string key2)
    {
        // A ve B setlerinin birleşimi
        var values = await _redisClient.SetCombineAsync(SetOperation.Union, key, key2);
        return Ok(new
        {
            values = values.Select(x => x.ToString()),
            message = "Set Getirildi! Key: " + key
        });
    }
    [HttpGet("Set/set-get-count")]
    public async Task<IActionResult> SetGetCount(string key)
    {
        // A setinin eleman sayısı
        var count = await _redisClient.SetLengthAsync(key);
        return Ok(new
        {
            count = count,
            message = "Set Getirildi! Key: " + key
        });
    }
    #endregion
    #region Sorted Set
    [HttpPost("SortedSet/sorted-set-add")]
    public async Task<IActionResult> SortedSetAdd(string key, string value, double score)
    {
        await _redisClient.SortedSetAddAsync(key, value, score);
        return Ok(new
        {
            message = "Eklendi! Key: " + key
        });
    }
    [HttpGet("SortedSet/sorted-set-get")]
    public async Task<IActionResult> SortedSetGet(string key)
    {
        var values = await _redisClient.SortedSetRangeByRankAsync(key, 0, -1);
        return Ok(new
        {
            values = values.Select(x => x.ToString()),
            message = "Sorted Set Getirildi! Key: " + key
        });
    }
    [HttpDelete("SortedSet/sorted-set-delete")]
    public async Task<IActionResult> SortedSetDelete(string key, string value)
    {
        await _redisClient.SortedSetRemoveAsync(key, value);
        return Ok(new
        {
            message = "Silindi! Key: " + key
        });
    }
    [HttpGet("SortedSet/sorted-set-get-count")]
    public async Task<IActionResult> SortedSetGetCount(string key)
    {
        var count = await _redisClient.SortedSetLengthAsync(key);
        return Ok(new
        {
            count = count,
            message = "Sorted Set Getirildi! Key: " + key
        });
    }
    #endregion
    #region Hash
    [HttpPost("Redis/hash-set")]
    public async Task<IActionResult> RedisHashSet(string key, string field, string value)
    {
        await _redisClient.HashSetAsync(key, field, value);
        return Ok(new
        {
            message = "Eklendi! Key: " + key + " Field: " + field + " Value: " + value
        });
    }
    [HttpGet("Redis/hash-get")]
    public async Task<IActionResult> RedisHashGet(string key, string field)
    {
        var value = await _redisClient.HashGetAsync(key, field);
        return Ok(new
        {
            value = value.ToString(),
            message = "Hash Getirildi! Key: " + key + " Field: " + field
        });
    }
    [HttpDelete("Redis/hash-delete")]
    public async Task<IActionResult> RedisHashDelete(string key, string field)
    {
        await _redisClient.HashDeleteAsync(key, field);
        return Ok(new
        {
            message = "Silindi! Key: " + key + " Field: " + field
        });
    }
    [HttpGet("Redis/hash-get-all")]
    public async Task<IActionResult> RedisHashGetAll(string key)
    {
        var values = await _redisClient.HashGetAllAsync(key);
        return Ok(new
        {
            values = values.Select(x => x.ToString()),
            message = "Hash Getirildi! Key: " + key
        });
    }
    [HttpGet("Redis/hash-get-count")]
    public async Task<IActionResult> RedisHashGetCount(string key)
    {
        var count = await _redisClient.HashLengthAsync(key);
        return Ok(new
        {
            count = count,
            message = "Hash Getirildi! Key: " + key
        });
    }
    #endregion
}