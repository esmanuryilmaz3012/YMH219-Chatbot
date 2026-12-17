using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Chatbot
{
    // Tek bir mesaj: kim yazdı (user/assistant) ve ne yazdı
    public class Mesaj
    {
        [JsonPropertyName("role")]
        public string Role { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }

    // Ollama'ya gönderilecek istek gövdesi
    public class IstekModeli
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        [JsonPropertyName("messages")]
        public List<Mesaj> Messages { get; set; }

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }

    // Ollama'dan dönen cevap
    public class CevapModeli
    {
        [JsonPropertyName("message")]
        public Mesaj Message { get; set; }
    }
}