# Redis Projesi

Bu proje, Redis veritabanı ile çalışan bir ASP.NET Core Web API uygulamasıdır. Redis'in farklı veri tiplerini kullanarak çeşitli işlemler yapabilirsiniz.

## Proje Yapısı

Proje iki ana klasörden oluşuyor:

### Redis Klasörü
Redis sunucularının konfigürasyon dosyalarını içerir:
- `redis-master.conf` - Ana Redis sunucusu ayarları (port 6379)
- `redis-replica.conf` - Yedek Redis sunucusu ayarları (master'dan veri kopyalar)
- `redis-sentinel1.conf`, `redis-sentinel2.conf`, `redis-sentinel3.conf` - Üç adet Sentinel sunucusu ayarları (portlar: 26379, 26380, 26381)

Sentinel sunucuları, master sunucu çöktüğünde otomatik olarak yeni master seçerek sistemin kesintisiz çalışmasını sağlar.

### RedisWebApp Klasörü
ASP.NET Core Web API uygulaması:
- Redis ile bağlantı kurma ve veri işleme
- Çeşitli Redis veri tipleri için API endpoint'leri
- Pub/Sub (yayınlama/abonelik) desteği
- Redis Stream desteği
- In-Memory Cache desteği

## Özellikler

### Redis Veri Tipleri

#### String
- Değer okuma ve yazma
- Sayısal değerleri artırma/azaltma
- String'e ekleme yapma
- Tüm key'leri listeleme

#### List
- Liste sonuna eleman ekleme
- Liste başından eleman çıkarma
- Liste elemanlarını okuma

#### Set
- Set'e eleman ekleme
- Set elemanlarını okuma
- İki set'in kesişimini bulma
- İki set'in birleşimini bulma
- Set eleman sayısını öğrenme

#### Sorted Set
- Skorlu eleman ekleme
- Sıralı elemanları okuma
- Eleman silme
- Eleman sayısını öğrenme

#### Hash
- Hash'e alan ekleme
- Hash alanını okuma
- Tüm hash'i okuma
- Hash alan sayısını öğrenme

### Diğer Özellikler

- **Pub/Sub**: Kanal bazlı mesajlaşma sistemi
- **Redis Stream**: Mesaj akışı ve consumer group desteği
- **In-Memory Cache**: Uygulama içi bellek cache'i
- **Sentinel Desteği**: Yüksek erişilebilirlik için otomatik failover

## Kurulum

### Gereksinimler
- .NET 10.0 SDK
- Redis sunucusu (Docker ile çalıştırılabilir)

### Çalıştırma

1. Redis sunucularını başlatın (Docker kullanarak):
```bash
docker-compose up -d
```

2. RedisWebApp projesini çalıştırın:
```bash
cd RedisWebApp
dotnet run
```

3. Swagger UI'ya erişin:
```
https://localhost:5001/swagger
```

## Kullanım

Uygulama çalıştıktan sonra Swagger UI üzerinden tüm API endpoint'lerine erişebilirsiniz. Her controller farklı bir Redis özelliğini test etmenizi sağlar:

- `/api/Redis` - Temel Redis veri tipi işlemleri
- `/api/RedisSentinel` - Sentinel bağlantı durumu ve test işlemleri
- `/api/PubSub` - Yayınlama ve abonelik işlemleri
- `/api/Stream` - Stream mesajlaşma işlemleri
- `/api/InMemoryCache` - In-Memory cache işlemleri

## Konfigürasyon

### appsettings.json

Uygulama, Redis bağlantısı için `appsettings.json` dosyasındaki ayarları kullanır:

```json
{
  "Redis": "localhost:6379",
  "RedisSentinel": {
    "ServiceName": "mymaster",
    "Sentinels": [
      "localhost:26379",
      "localhost:26380",
      "localhost:26381"
    ],
    "DefaultDatabase": 0,
    "AllowAdmin": true
  }
}
```

Eğer Sentinel konfigürasyonu varsa, uygulama otomatik olarak Sentinel üzerinden bağlanır. Yoksa direkt Redis sunucusuna bağlanır.

### Redis Konfigürasyonları

- **Master**: Port 6379, tüm yazma işlemleri burada yapılır
- **Replica**: Master'dan veri kopyalar, sadece okuma işlemleri için kullanılır
- **Sentinel**: Master'ı izler ve çökme durumunda otomatik failover yapar

## Notlar

- Uygulama başlatıldığında `test_stream` adlı bir stream için otomatik consumer başlatılır
- Sentinel bağlantısı başarısız olursa, uygulama otomatik olarak localhost:6379'a bağlanmaya çalışır
- Tüm Redis işlemleri asenkron olarak çalışır

