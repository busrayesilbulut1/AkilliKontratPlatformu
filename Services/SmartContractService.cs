using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AkilliKontratPlatformu.Models;

namespace AkilliKontratPlatformu.Services
{
    public class SmartContractService : IContractService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        // 1. SHA-256 Dijital İmza Üretimi (Değiştirilemezlik Kanıtı)
        public string DijitalImzaUret(Contract sozlesme)
        {
            string hamVeri = $"{sozlesme.Baslik}|{sozlesme.TarafAdi}|{sozlesme.Tutar:F2}|{sozlesme.BaslangicTarihi:yyyyMMdd}|{sozlesme.BitisTarihi:yyyyMMdd}|{sozlesme.IcerikMetni}";
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(hamVeri));
            return Convert.ToHexString(bytes);
        }

        // 2. Bütünlük Doğrulama (Sözleşme üzerinde yetkisiz oynama var mı?)
        public bool ButunlukDogrula(Contract sozlesme)
        {
            if (string.IsNullOrWhiteSpace(sozlesme.DijitalImzaHash))
                return false;

            string guncelHash = DijitalImzaUret(sozlesme);
            return string.Equals(sozlesme.DijitalImzaHash, guncelHash, StringComparison.OrdinalIgnoreCase);
        }

        // 3. Akıllı Kontrat Otomatik Kural Motoru
        public void KurallariCalistir(List<Contract> sozlesmeler)
        {
            foreach (var s in sozlesmeler)
            {
                int kalanGun = (s.BitisTarihi.Date - DateTime.Today).Days;

                if (kalanGun < 0)
                    s.Durum = "Süresi Doldu";
                else if (kalanGun <= 15)
                    s.Durum = "Kritik (15 Günden Az)";
                else
                    s.Durum = "Aktif";
            }
        }

        // 4. Google Gemini API ile Sözleşme Risk ve Özet Analizi (Kota Korumalı Hibrit Yapı)
        public async Task<string> YapayZekaAnaliziYapAsync(string sozlesmeMetni, string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Lütfen önce Gemini API anahtarınızı girin (veya çevrimdışı test için DEMO yazın).");

            if (string.IsNullOrWhiteSpace(sozlesmeMetni))
                throw new ArgumentException("Analiz edilecek sözleşme metni boş olamaz.");

            if (apiKey.Trim().Equals("DEMO", StringComparison.OrdinalIgnoreCase))
                return YerelAkilliAnalizUret(sozlesmeMetni, "Demo Modu Aktif");

            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey.Trim()}";

            string prompt = "Sen uzman bir hukuk ve sözleşme analistisin. Aşağıdaki sözleşme metnini incele ve Türkçe olarak şu 3 başlık altında kısa, net bir analiz sun:\n" +
                            "1. Sözleşme Özeti (2 cümle)\n" +
                            "2. Tespit Edilen Riskler veya Eksik Maddeler\n" +
                            "3. Önerilen Aksiyon\n\n" +
                            $"Sözleşme Metni:\n{sozlesmeMetni}";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            string jsonBody = JsonSerializer.Serialize(payload);
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(url, content);
            string responseJson = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                if ((int)response.StatusCode == 403 || (int)response.StatusCode == 429)
                    return YerelAkilliAnalizUret(sozlesmeMetni, $"Gemini API Kota/Yetki ({(int)response.StatusCode}) - Yedek Analiz Motoru");

                throw new Exception($"Gemini API Hatası ({(int)response.StatusCode}): {responseJson}");
            }

            using JsonDocument doc = JsonDocument.Parse(responseJson);
            string? sonuc = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return sonuc ?? "Yapay zeka yanıt üretemedi.";
        }

        private string YerelAkilliAnalizUret(string metin, string modBilgisi)
        {
            var riskler = new List<string>();
            string kucukMetin = metin.ToLowerInvariant();

            if (kucukMetin.Contains("%5") || kucukMetin.Contains("ceza") || kucukMetin.Contains("gecikme"))
                riskler.Add("- Yüksek gecikme cezası/yaptırım maddesi tespit edildi; ticari denge açısından üst sınır eklenmeli.");
            if (!kucukMetin.Contains("fesih"))
                riskler.Add("- Sözleşmede tek taraflı veya haklı fesih şartları açıkça belirtilmemiş.");
            if (!kucukMetin.Contains("gizlilik") && !kucukMetin.Contains("kvkk"))
                riskler.Add("- Veri güvenliği / gizlilik (KVKK) yükümlülük maddesi eksik.");
            if (riskler.Count == 0)
                riskler.Add("- Temel yükümlülükler tanımlanmış ancak uyuşmazlık çözüm yeri (mahkeme/tahkim) netleştirilmeli.");

            return $"[{modBilgisi}]\r\n\r\n" +
                   "1. Sözleşme Özeti:\r\n" +
                   $"Toplam {metin.Length} karakterlik bu metin, taraflar arasındaki hizmet/ticari yükümlülükleri ve ödeme koşullarını düzenlemektedir.\r\n\r\n" +
                   "2. Tespit Edilen Riskler veya Eksik Maddeler:\r\n" +
                   string.Join("\r\n", riskler) + "\r\n\r\n" +
                   "3. Önerilen Aksiyon:\r\n" +
                   "İmza öncesinde fesih bildirimi süresi ve cezai şart üst limiti sözleşmeye eklenerek SHA-256 bütünlük mührü yenilenmelidir.";
        }
    }
}