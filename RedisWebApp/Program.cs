using Microsoft.OpenApi;
using RedisWebApp.Service;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// Memory Cache bağlantısını yapıyoruz
builder.Services.AddMemoryCache();
builder.Services.AddHostedService<TestStreamConsumer>();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "RedisWebApp", Version = "v1" });
});

// Redis Sentinel bağlantısını yapıyoruz
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var sentinelSection = builder.Configuration.GetSection("RedisSentinel");
    
    // Sentinel konfigürasyonu varsa Sentinel üzerinden bağlan
    if (sentinelSection.Exists())
    {
        var serviceName = sentinelSection["ServiceName"];
        var sentinels = sentinelSection.GetSection("Sentinels").Get<string[]>();
        var defaultDatabase = int.Parse(sentinelSection["DefaultDatabase"] ?? "0");
        var allowAdmin = bool.Parse(sentinelSection["AllowAdmin"] ?? "false");

        var options = new ConfigurationOptions
        {
            ServiceName = serviceName,
            DefaultDatabase = defaultDatabase,
            AllowAdmin = allowAdmin,
            AbortOnConnectFail = false,
            ConnectTimeout = 10000, // 10 saniye
            SyncTimeout = 10000,    // 10 saniye
            AsyncTimeout = 10000,   // 10 saniye
            ConfigCheckSeconds = 10, // Sentinel konfigürasyonunu 10 saniyede bir kontrol et
            TieBreaker = "", // TieBreaker kullanma
            // Docker network hostname'lerini localhost'a map et
            ResolveDns = true // DNS çözümlemesini etkinleştir
        };

        // Sentinel endpoint'lerini ekle
        foreach (var sentinel in sentinels!)
        {
            options.EndPoints.Add(sentinel);
        }

        try
        {
            var connection = ConnectionMultiplexer.Connect(options);
            
            // Bağlantı durumunu kontrol et
            connection.ConnectionFailed += (sender, e) =>
            {
                Console.WriteLine($"Redis bağlantı hatası: {e.EndPoint} - {e.FailureType}");
            };
            
            connection.ConnectionRestored += (sender, e) =>
            {
                Console.WriteLine($"Redis bağlantısı yeniden kuruldu: {e.EndPoint}");
            };
            
            // Master endpoint'i localhost'a map et (Docker network hostname sorunu için)
            connection.ConfigurationChanged += (sender, e) =>
            {
                Console.WriteLine($"Redis konfigürasyonu değişti: {e.EndPoint}");
            };
            
            return connection;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Sentinel bağlantı hatası: {ex.Message}");
            // Sentinel bağlantısı başarısız olursa, fallback olarak direkt localhost'a bağlan
            Console.WriteLine("Fallback: localhost:6379'a bağlanılıyor...");
            var fallbackOptions = new ConfigurationOptions
            {
                EndPoints = { "localhost:6379" },
                DefaultDatabase = defaultDatabase,
                AbortOnConnectFail = false,
                ConnectTimeout = 5000
            };
            return ConnectionMultiplexer.Connect(fallbackOptions);
        }
    }
    
    // Sentinel yoksa normal Redis bağlantısı
    return ConnectionMultiplexer.Connect(builder.Configuration["Redis"]!);
});
// Redis veritabanını yapıyoruz
builder.Services.AddSingleton<IDatabase>(sp =>
{
    return sp.GetRequiredService<IConnectionMultiplexer>().GetDatabase();
});

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "RedisWebApp v1");
    });
}

app.UseAuthorization();
app.MapControllers();
app.UseHttpsRedirection();
app.Run();