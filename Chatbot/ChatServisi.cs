using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Chatbot
{
    public class ChatServisi
    {
        // Tüm sınıf örnekleri için tek bir HttpClient
        private static readonly HttpClient _istemci = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2)
        };

        private const string OllamaAdresi = "http://localhost:11434/api/chat";

        private readonly string _model;
        private readonly List<Mesaj> _gecmis = new List<Mesaj>();

        public ChatServisi(string model = "llama3.2:latest")
        {
            _model = model;
        }

        // Form tarafının geçmişi okuyabilmesi için salt okunur görünüm
        public IReadOnlyList<Mesaj> Gecmis => _gecmis;

        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            // 1. Kullanıcının mesajını geçmişe ekle
            _gecmis.Add(new Mesaj { Role = "user", Content = kullaniciMesaji });

            try
            {
                // 2. İsteği hazırla
                var istek = new IstekModeli
                {
                    Model = _model,
                    Messages = _gecmis,
                    Stream = false
                };

                string json = JsonSerializer.Serialize(istek);
                using var icerik = new StringContent(json, Encoding.UTF8, "application/json");

                // 3. POST isteğini gönder ve cevabı bekle
                using HttpResponseMessage cevap = await _istemci.PostAsync(OllamaAdresi, icerik);
                cevap.EnsureSuccessStatusCode();

                // 4. Cevabı oku ve çöz
                string govde = await cevap.Content.ReadAsStringAsync();
                CevapModeli sonuc = JsonSerializer.Deserialize<CevapModeli>(govde);

                string yanit = sonuc?.Message?.Content ?? "(Boş yanıt)";

                // 5. Botun cevabını da geçmişe ekle ki sonraki mesajlarda bağlam korunsun
                _gecmis.Add(new Mesaj { Role = "assistant", Content = yanit });

                return yanit;
            }
            catch (HttpRequestException)
            {
                // Servis kapalı veya ulaşılamıyor
                GeriAl();
                return "Hata: Ollama servisine ulaşılamadı. Ollama'nın açık olduğundan emin ol.";
            }
            catch (OperationCanceledException)
            {
                // Zaman aşımı (TaskCanceledException da buraya girer)
                GeriAl();
                return "Hata: Model çok uzun sürdü, zaman aşımına uğradı.";
            }
            catch (JsonException)
            {
                GeriAl();
                return "Hata: Sunucudan beklenmeyen bir cevap geldi.";
            }
        }

        // Hata olduğunda eklediğimiz kullanıcı mesajını geri alıyoruz.
        // Böylece bir sonraki denemede aynı mesaj iki kez gitmez.
        private void GeriAl()
        {
            if (_gecmis.Count > 0)
                _gecmis.RemoveAt(_gecmis.Count - 1);
        }
    }
}