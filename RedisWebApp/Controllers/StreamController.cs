using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace RedisWebApp.Controllers;
[ApiController]
[Route("api/[controller]")]
public class StreamController : ControllerBase
{
    private readonly IConnectionMultiplexer _connectionMultiplexer;
    private readonly IDatabase _database;
    public StreamController(IConnectionMultiplexer connectionMultiplexer)
    {
        _connectionMultiplexer = connectionMultiplexer;
        _database = connectionMultiplexer.GetDatabase();
    }

    // 1. Stream'e mesaj ekle
    [HttpPost("Stream/add")]
    public async Task<IActionResult> Add([FromBody] MessageInput input)
    {
        var id = await _database.StreamAddAsync(input.Key, new NameValueEntry[] {
            new NameValueEntry("value", input.Value)
        });
        return Ok(new { message = $"Stream mesaj eklendi! Key: {input.Key}", id });
    }

    // Consumer Group oluştur
    [HttpPost("Stream/create-group")]
    public async Task<IActionResult> CreateGroup([FromQuery] string streamKey, [FromQuery] string groupName, [FromQuery] string startId = "0-0")
    {
        try
        {
            await _database.StreamCreateConsumerGroupAsync(streamKey, groupName, startId);
            return Ok(new { message = $"Consumer group oluşturuldu! Stream: {streamKey}, Group: {groupName}" });
        }
        catch (RedisServerException ex) when (ex.Message.Contains("BUSYGROUP"))
        {
            return BadRequest(new { message = $"Consumer group zaten mevcut! Stream: {streamKey}, Group: {groupName}" });
        }
    }

    // 2. Stream'den belirli miktarda mesajları al
    [HttpGet("Stream/read")]
    public async Task<IActionResult> Read([FromQuery] string key, [FromQuery] int count = 5)
    {
        var entries = await _database.StreamReadAsync(key, "0-0", count: count);
        var result = entries.Select(e => new
        {
            id = e.Id.ToString(),
            values = e.Values.ToDictionary(x => x.Name.ToString(), x => x.Value.ToString())
        }).ToList();

        return Ok(new { messages = result });
    }

    // 3. Stream sil
    [HttpDelete("Stream/delete")]
    public async Task<IActionResult> Delete([FromQuery] string key)
    {
        bool exists = await _database.KeyDeleteAsync(key);
        return Ok(new { message = exists ? $"Stream silindi! Key: {key}" : $"Stream bulunamadı! Key: {key}" });
    }

    // 4. Stream uzunluğunu getir
    [HttpGet("Stream/length")]
    public async Task<IActionResult> Length([FromQuery] string key)
    {
        var length = await _database.StreamLengthAsync(key);
        return Ok(new { key, length });
    }

    // 5. Mesaj id ile sil
    [HttpDelete("Stream/delete-by-id")]
    public async Task<IActionResult> DeleteById([FromQuery] string key, [FromQuery] string id)
    {
        long delCount = await _database.StreamDeleteAsync(key, new RedisValue[] { id });
        return Ok(new { message = $"Silinen mesaj sayısı: {delCount}", key, id });
    }
    [HttpGet("send")]
    public async Task<IActionResult> SendMessage(string msg = "hello")
    {

        await _database.StreamAddAsync(
            key: "test_stream",
            new NameValueEntry[] {
                new NameValueEntry("text", msg)
            }
        );

        return Ok("sent");
    }
    public record MessageInput(string Key, string Value);
}