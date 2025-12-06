using StackExchange.Redis;
namespace RedisWebApp.Service;
public class TestStreamConsumer : BackgroundService
{
    private readonly IConnectionMultiplexer _redis;
    private const string StreamKey = "test_stream";
    private const string Group = "test_group";
    private const string Consumer = "c1";

    public TestStreamConsumer(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();

        // Consumer Group oluştur (varsa hata atar, onu yok sayıyoruz)
        try
        {
            await db.StreamCreateConsumerGroupAsync(StreamKey, Group, "0-0");
        }
        catch (RedisServerException ex) when (ex.Message.Contains("BUSYGROUP"))
        {
            // grup zaten varsa bir şey yapma
        }

        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var db = _redis.GetDatabase();

        while (!stoppingToken.IsCancellationRequested)
        {
            // Grup'tan mesajları oku
            var entries = await db.StreamReadGroupAsync(
                StreamKey,
                Group,
                Consumer,
                ">",
                count: 10
            );

            foreach (var entry in entries)
            {
                var text = entry.Values[0].Value!;
                Console.WriteLine($"Mesaj alındı: {text}");

                await db.StreamAcknowledgeAsync(StreamKey, Group, entry.Id);
            }

            await Task.Delay(300, stoppingToken);
        }
    }
}