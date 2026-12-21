using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Proje.Adil_Staj
{
    public class GitHubRepoOzeti
    {
        public string ProjeAdi { get; set; } = string.Empty;
        public string Dil { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public List<string> Etiketler { get; set; } = new List<string>();
        public bool ForkMu { get; set; }
    }

    public class GitHubProfilOzeti
    {
        public List<GitHubRepoOzeti> Repolar { get; set; } = new List<GitHubRepoOzeti>();
        public List<string> TespitEdilenYetenekler { get; set; } = new List<string>();
        public string AnonimOzetMetni { get; set; } = string.Empty;

        public string YetenekMetniOlustur()
        {
            if (TespitEdilenYetenekler.Count == 0)
                return "GitHub Projeleri";

            return string.Join(", ", TespitEdilenYetenekler);
        }
    }

    public class GitHubServisi
    {
        private static readonly HttpClient _http = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            HttpClient client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("AdilStajPlatformu/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return client;
        }

        public static string KullaniciAdiAyikla(string githubLinki)
        {
            if (string.IsNullOrWhiteSpace(githubLinki))
                throw new Exception("Lütfen geçerli bir GitHub profil linki giriniz!");

            string ham = githubLinki.Trim();
            if (!ham.Contains("://") && ham.IndexOf("github.com", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ham = "https://" + ham;
            }

            string kullanici;
            if (ham.Contains("://"))
            {
                if (!Uri.TryCreate(ham, UriKind.Absolute, out Uri? uri))
                    throw new Exception("GitHub linki geçerli bir URL formatında değil!");

                string host = uri.Host.ToLowerInvariant();
                if (host != "github.com" && host != "www.github.com")
                    throw new Exception("Sadece github.com profil linkleri desteklenmektedir!");

                string[] parcalar = uri.AbsolutePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                if (parcalar.Length == 0)
                    throw new Exception("GitHub linkinde kullanıcı adı bulunamadı!");

                kullanici = parcalar[0];
            }
            else
            {
                kullanici = ham.TrimStart('@').Trim('/');
                if (kullanici.Contains("/"))
                    throw new Exception("Geçersiz GitHub kullanıcı adı!");
            }

            if (kullanici.Length < 1 || kullanici.Length > 39 ||
                kullanici.StartsWith("-") || kullanici.EndsWith("-") || kullanici.Contains("--"))
            {
                throw new Exception("Geçersiz GitHub kullanıcı adı!");
            }

            foreach (char ch in kullanici)
            {
                if (!(char.IsLetterOrDigit(ch) || ch == '-'))
                    throw new Exception("GitHub kullanıcı adı geçersiz karakter içeriyor!");
            }

            return kullanici;
        }

        public async Task<GitHubProfilOzeti> ProfilGetirAsync(string githubLinki)
        {
            string kullaniciAdi = KullaniciAdiAyikla(githubLinki);
            string url = $"https://api.github.com/users/{Uri.EscapeDataString(kullaniciAdi)}/repos?per_page=15&sort=updated";

            HttpResponseMessage yanit;
            try
            {
                yanit = await _http.GetAsync(url);
            }
            catch (TaskCanceledException)
            {
                throw new Exception("GitHub bağlantısı zaman aşımına uğradı. Lütfen tekrar deneyiniz.");
            }
            catch (HttpRequestException)
            {
                throw new Exception("GitHub'a bağlanılamadı. İnternet bağlantınızı kontrol ediniz.");
            }

            using (yanit)
            {
                if (yanit.StatusCode == HttpStatusCode.NotFound)
                    throw new Exception("Bu GitHub profili bulunamadı. Linki kontrol ediniz.");

                if ((int)yanit.StatusCode == 403 || (int)yanit.StatusCode == 429)
                    throw new Exception("GitHub istek sınırına ulaşıldı. Bir süre sonra tekrar deneyiniz.");

                if (!yanit.IsSuccessStatusCode)
                    throw new Exception($"GitHub API hatası (HTTP {(int)yanit.StatusCode}).");

                string json = await yanit.Content.ReadAsStringAsync();

                List<GitHubRepoOzeti> tumRepolar = new List<GitHubRepoOzeti>();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.ValueKind != JsonValueKind.Array)
                        throw new Exception("GitHub'dan beklenmeyen bir yanıt alındı.");

                    foreach (JsonElement item in doc.RootElement.EnumerateArray())
                    {
                        GitHubRepoOzeti repo = new GitHubRepoOzeti();

                        if (item.TryGetProperty("name", out JsonElement adEl) && adEl.ValueKind == JsonValueKind.String)
                            repo.ProjeAdi = adEl.GetString() ?? string.Empty;

                        if (item.TryGetProperty("language", out JsonElement dilEl) && dilEl.ValueKind == JsonValueKind.String)
                            repo.Dil = dilEl.GetString() ?? string.Empty;

                        if (item.TryGetProperty("description", out JsonElement aciklamaEl) && aciklamaEl.ValueKind == JsonValueKind.String)
                            repo.Aciklama = aciklamaEl.GetString() ?? string.Empty;

                        if (item.TryGetProperty("fork", out JsonElement forkEl) &&
                            (forkEl.ValueKind == JsonValueKind.True || forkEl.ValueKind == JsonValueKind.False))
                        {
                            repo.ForkMu = forkEl.GetBoolean();
                        }

                        if (item.TryGetProperty("topics", out JsonElement topicsEl) && topicsEl.ValueKind == JsonValueKind.Array)
                        {
                            foreach (JsonElement topic in topicsEl.EnumerateArray())
                            {
                                if (topic.ValueKind == JsonValueKind.String)
                                {
                                    string t = topic.GetString() ?? string.Empty;
                                    if (!string.IsNullOrWhiteSpace(t))
                                        repo.Etiketler.Add(t.Trim());
                                }
                            }
                        }

                        tumRepolar.Add(repo);
                    }
                }

                if (tumRepolar.Count == 0)
                    throw new Exception("Bu GitHub hesabında herkese açık repo bulunamadı.");

                // Önce kendi repolarını (fork olmayanları) al; hiç yoksa forkları kullan.
                List<GitHubRepoOzeti> secilenRepolar = new List<GitHubRepoOzeti>();
                foreach (GitHubRepoOzeti r in tumRepolar)
                {
                    if (!r.ForkMu && secilenRepolar.Count < 10)
                        secilenRepolar.Add(r);
                }
                if (secilenRepolar.Count == 0)
                {
                    foreach (GitHubRepoOzeti r in tumRepolar)
                    {
                        if (secilenRepolar.Count < 10)
                            secilenRepolar.Add(r);
                    }
                }

                GitHubProfilOzeti ozet = new GitHubProfilOzeti
                {
                    Repolar = secilenRepolar
                };

                HashSet<string> eklenenler = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                StringBuilder sb = new StringBuilder();
                int sira = 1;

                foreach (GitHubRepoOzeti r in secilenRepolar)
                {
                    if (!string.IsNullOrWhiteSpace(r.Dil) && eklenenler.Add(r.Dil.Trim()))
                        ozet.TespitEdilenYetenekler.Add(r.Dil.Trim());

                    foreach (string etiket in r.Etiketler)
                    {
                        if (eklenenler.Add(etiket))
                            ozet.TespitEdilenYetenekler.Add(etiket);
                    }

                    // Anonimlik için kullanıcı adını proje adı ve açıklamadan temizle.
                    string guvenliAd = string.IsNullOrWhiteSpace(r.ProjeAdi)
                        ? $"Proje-{sira}"
                        : r.ProjeAdi.Replace(kullaniciAdi, "[gizli]", StringComparison.OrdinalIgnoreCase);

                    string guvenliAciklama = string.IsNullOrWhiteSpace(r.Aciklama)
                        ? "Açıklama yok"
                        : r.Aciklama.Replace(kullaniciAdi, "[gizli]", StringComparison.OrdinalIgnoreCase);

                    string dilMetni = string.IsNullOrWhiteSpace(r.Dil) ? "Belirsiz" : r.Dil;
                    string etiketMetni = r.Etiketler.Count == 0 ? "-" : string.Join(", ", r.Etiketler);

                    sb.AppendLine($"Proje {sira} ({guvenliAd}): Dil={dilMetni} | Etiketler={etiketMetni} | Açıklama={guvenliAciklama}");
                    sira++;
                }

                ozet.AnonimOzetMetni = sb.ToString().Trim();
                return ozet;
            }
        }
    }
}