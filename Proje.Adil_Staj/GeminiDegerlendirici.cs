using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Proje.Adil_Staj
{
    public class GeminiDegerlendirici : IAiDegerlendirici
    {
        private static readonly HttpClient _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(25)
        };

        private readonly string _apiKey;
        private readonly string _model;

        public GeminiDegerlendirici(string apiKey, string model = "gemini-3.5-flash-lite")
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("Gemini API anahtarı boş olamaz!");

            _apiKey = apiKey.Trim();
            _model = string.IsNullOrWhiteSpace(model) ? "gemini-3.5-flash-lite" : model.Trim();
        }

        public async Task<DegerlendirmeSonucu> DegerlendirAsync(
            string adayYetenekler,
            string anonimProjeOzeti,
            int tecrubeYili,
            string ilanBaslik,
            string arananYetenekler)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent";

            string prompt =
                "Sen adil ve tarafsız bir teknik işe alım değerlendiricisisin. " +
                "Adayın anonim GitHub projelerini iş ilanıyla karşılaştırıp gerçek proje uyumunu puanla.\n" +
                "Kurallar:\n" +
                "- İsim, e-posta veya kullanıcı adı tahmin etme; gerekçede yalnızca projeler ve teknik uyumdan bahset.\n" +
                "- Farklı yazımları ve yakın teknolojileri adil değerlendir (ör: C# / csharp, SQL / SQLite / MSSQL).\n" +
                "- uyumPuani 0 ile 100 arasında sayısal bir değer olsun.\n" +
                "- gerekce en fazla 2 kısa Türkçe cümle olsun.\n\n" +
                $"İlan Başlığı: {ilanBaslik}\n" +
                $"Aranan Yetenekler: {arananYetenekler}\n" +
                $"Aday Tecrübesi: {tecrubeYili} yıl\n" +
                $"GitHub'dan Algılanan Diller/Etiketler: {adayYetenekler}\n" +
                $"Anonim GitHub Proje Özeti:\n{(string.IsNullOrWhiteSpace(anonimProjeOzeti) ? "Proje özeti yok" : anonimProjeOzeti)}";

            var istekGovdesi = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = prompt } }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.2,
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            uyumPuani = new { type = "NUMBER" },
                            yetenekler = new
                            {
                                type = "ARRAY",
                                items = new { type = "STRING" }
                            },
                            gerekce = new { type = "STRING" }
                        },
                        required = new[] { "uyumPuani", "yetenekler", "gerekce" }
                    }
                }
            };

            string jsonBody = JsonSerializer.Serialize(istekGovdesi);
            using HttpRequestMessage istek = new HttpRequestMessage(HttpMethod.Post, url);
            istek.Headers.Add("x-goog-api-key", _apiKey);
            istek.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            using HttpResponseMessage yanit = await _http.SendAsync(istek);
            if (!yanit.IsSuccessStatusCode)
                throw new Exception($"Gemini API hatası (HTTP {(int)yanit.StatusCode}).");

            string yanitJson = await yanit.Content.ReadAsStringAsync();
            string modelMetni = ModelMetniniAyikla(yanitJson);

            using JsonDocument sonucDoc = JsonDocument.Parse(modelMetni);
            JsonElement root = sonucDoc.RootElement;

            double puan = 0;
            if (root.TryGetProperty("uyumPuani", out JsonElement puanEl) && puanEl.TryGetDouble(out double okunanPuan))
                puan = Math.Max(0, Math.Min(100, Math.Round(okunanPuan, 1)));

            List<string> cikarilanlar = new List<string>();
            if (root.TryGetProperty("yetenekler", out JsonElement yetEl) && yetEl.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement y in yetEl.EnumerateArray())
                {
                    if (y.ValueKind == JsonValueKind.String)
                    {
                        string s = y.GetString() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(s))
                            cikarilanlar.Add(s.Trim());
                    }
                }
            }

            string gerekce = string.Empty;
            if (root.TryGetProperty("gerekce", out JsonElement gEl) && gEl.ValueKind == JsonValueKind.String)
                gerekce = gEl.GetString() ?? string.Empty;

            return new DegerlendirmeSonucu
            {
                UyumOrani = puan,
                CikarilanYetenekler = cikarilanlar,
                Gerekce = gerekce.Trim(),
                Kaynak = $"Gemini AI ({_model})"
            };
        }

        private static string ModelMetniniAyikla(string yanitJson)
        {
            using JsonDocument doc = JsonDocument.Parse(yanitJson);
            if (!doc.RootElement.TryGetProperty("candidates", out JsonElement candidates) ||
                candidates.ValueKind != JsonValueKind.Array ||
                candidates.GetArrayLength() == 0)
            {
                throw new Exception("Gemini yanıtında sonuç bulunamadı.");
            }

            JsonElement content = candidates[0].GetProperty("content");
            JsonElement parts = content.GetProperty("parts");

            string? sonMetin = null;
            foreach (JsonElement part in parts.EnumerateArray())
            {
                bool dusunceMi = part.TryGetProperty("thought", out JsonElement th) && th.ValueKind == JsonValueKind.True;
                if (dusunceMi)
                    continue;

                if (part.TryGetProperty("text", out JsonElement textEl) && textEl.ValueKind == JsonValueKind.String)
                    sonMetin = textEl.GetString();
            }

            if (string.IsNullOrWhiteSpace(sonMetin))
                throw new Exception("Gemini yanıtı boş döndü.");

            return sonMetin.Trim();
        }
    }

    public class YedekDegerlendirici : IAiDegerlendirici
    {
        public Task<DegerlendirmeSonucu> DegerlendirAsync(
            string adayYetenekler,
            string anonimProjeOzeti,
            int tecrubeYili,
            string ilanBaslik,
            string arananYetenekler)
        {
            string havuz = (adayYetenekler + " " + anonimProjeOzeti).ToLowerInvariant();
            string[] arananlar = (arananYetenekler ?? string.Empty).Split(',');

            List<string> eslesenler = new List<string>();
            List<string> eksikler = new List<string>();

            foreach (string ham in arananlar)
            {
                string aranan = ham.Trim();
                if (string.IsNullOrEmpty(aranan))
                    continue;

                if (havuz.Contains(aranan.ToLowerInvariant()))
                    eslesenler.Add(aranan);
                else
                    eksikler.Add(aranan);
            }

            int toplam = eslesenler.Count + eksikler.Count;
            double oran = toplam == 0 ? 0 : Math.Round((double)eslesenler.Count / toplam * 100, 1);

            string gerekce = toplam == 0
                ? "İlanda aranan kriter belirtilmemiş."
                : $"Yedek analiz (AI anahtarı yok/ulaşılamadı). Eşleşen: {(eslesenler.Count > 0 ? string.Join(", ", eslesenler) : "yok")}.";

            return Task.FromResult(new DegerlendirmeSonucu
            {
                UyumOrani = oran,
                CikarilanYetenekler = eslesenler,
                Gerekce = gerekce,
                Kaynak = "Yedek Analiz"
            });
        }
    }

    public class HibritAiDegerlendirici : IAiDegerlendirici
    {
        private readonly IAiDegerlendirici? _ai;
        private readonly IAiDegerlendirici _yedek = new YedekDegerlendirici();

        public HibritAiDegerlendirici(string? geminiApiKey = null, string model = "gemini-3.5-flash-lite")
        {
            string? anahtar = string.IsNullOrWhiteSpace(geminiApiKey)
                ? Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                : geminiApiKey;

            if (!string.IsNullOrWhiteSpace(anahtar))
            {
                _ai = new GeminiDegerlendirici(anahtar, model);
            }
        }

        public async Task<DegerlendirmeSonucu> DegerlendirAsync(
            string adayYetenekler,
            string anonimProjeOzeti,
            int tecrubeYili,
            string ilanBaslik,
            string arananYetenekler)
        {
            if (_ai != null)
            {
                try
                {
                    return await _ai.DegerlendirAsync(
                        adayYetenekler,
                        anonimProjeOzeti,
                        tecrubeYili,
                        ilanBaslik,
                        arananYetenekler);
                }
                catch
                {
                    // API hatası, kota aşımı veya internet kesintisinde yedeğe düş.
                }
            }

            return await _yedek.DegerlendirAsync(
                adayYetenekler,
                anonimProjeOzeti,
                tecrubeYili,
                ilanBaslik,
                arananYetenekler);
        }
    }
}