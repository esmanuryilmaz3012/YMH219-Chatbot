# YMH219-Chatbot

Windows Forms ile geliştirilmiş, yerel bir LLM (Ollama üzerinden `llama3.2`) ile konuşan basit bir sohbet uygulaması. Kullanıcı mesaj yazar, bot cevap verir ve konuşma geçmişi tutulduğu için bot önceki mesajların bağlamını korur. Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında geliştirilmiştir.

## Kullanılan Teknolojiler

- C# / .NET (Visual Studio, Windows Forms)
- `System.Net.Http.HttpClient` ile HTTP POST istekleri
- `System.Text.Json` ile JSON serileştirme ve çözümleme
- `async` / `await` ile asenkron programlama
- Ollama (yerel LLM sunucusu), model: `llama3.2:latest`

Ek bir NuGet paketi kullanılmamıştır. Tüm bileşenler .NET'in kendi kütüphanelerinden gelir.

## Mimari

- **`ChatModelleri.cs`**: Ollama'ya gönderilen istek ve gelen cevap için veri sınıfları (`Mesaj`, `IstekModeli`, `CevapModeli`).
- **`ChatServisi.cs`**: Konuşma geçmişini tutar, Ollama'ya POST isteği gönderir ve hataları yakalayıp kullanıcıya anlaşılır bir mesaj döndürür.
- **`Form1.cs`**: Arayüz. Mesajı alır, `ChatServisi`'ne iletir ve cevabı ekrana yazar.

## Kurulum ve Çalıştırma

1. [Ollama](https://ollama.com) uygulamasını indirip kurun.
2. Modeli indirin:
   ```
   ollama pull llama3.2
   ```
3. Ollama'nın çalıştığından emin olun. Tarayıcıda `http://localhost:11434` adresini açtığınızda "Ollama is running" yazmalıdır.
4. Bu depoyu klonlayın:
   ```
   git clone https://github.com/esmanuryilmaz3012/YMH219-Chatbot.git
   ```
5. Klasördeki `.sln` dosyasını Visual Studio ile açın.
6. `F5` ile çalıştırın ve mesaj yazmaya başlayın.

Model farklıysa `ChatServisi.cs` içindeki varsayılan model adını (`llama3.2:latest`) değiştirmeniz yeterlidir.

## Özellikler

- Mesaj yazıp gönderme. Gönder butonuna tıklayarak ya da Enter tuşuna basarak.
- Konuşma geçmişini koruma. Bot önceki mesajlardaki bilgileri kullanabilir.
- Cevap beklenirken butonun geçici olarak devre dışı kalması, böylece mesajların karışmaması.
- Servise ulaşılamadığında veya zaman aşımında uygulamanın çökmeden hata mesajı göstermesi.

## Ekran Görüntüleri

**Sohbet ekranı**

![Sohbet ekranı](screenshots/sohbet.png)

**Ollama kapalıyken hata mesajı**

![Hata ekranı](screenshots/hata-ollama-kapali.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Her istekte tüm konuşma geçmişi gönderildiği için konuşma uzadıkça istek büyür ve yanıt süresi artabilir.
- Konuşma geçmişi yalnızca uygulama açıkken bellekte tutulur. Uygulama kapatıldığında geçmiş silinir.
- `llama3.2` küçük bir model olduğu için bağlamı her zaman doğru kullanamayabilir. Örneğin bir denemede bot, kullanıcının söylemediği bir ismi kendisi uydurmuştur.
- Model ilk kullanımda belleğe yüklenirken cevap birkaç saniye ya da daha uzun sürebilir.
- Sistem talimatı (bota rol verme), geçmişi dosyaya kaydetme ve model seçme gibi isteğe bağlı geliştirmeler eklenmemiştir.

--------------------

- **Öğrenci:** Esmanur Yılmaz - 250541033
