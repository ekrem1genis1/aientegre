using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonelTakipSistemi.Data; // Veritabanı klasörümüzü ekledik
using System.Linq; // Veri sorgulamak için
using System.Text;
using System.Text.Json;

namespace PersonelTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CopilotController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context; // Veritabanı bağlantımızı ekledik

        // Constructor (Kurucu) içine veritabanımızı (AppDbContext) dahil ettik
        public CopilotController(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public class ChatIstek
        {
            public string Mesaj { get; set; } = string.Empty;
        }

        [HttpPost]
        public async Task<IActionResult> SoruSor([FromBody] ChatIstek istek)
        {
            if (string.IsNullOrWhiteSpace(istek.Mesaj))
            {
                return Json(new { cevap = "Lütfen bir soru sorun." });
            }

            try
            {
                // 1. ADIM: VERİTABANINDAN GÜNCEL BİLGİLERİ ÇEK
                // Çok fazla veri yollayıp yapay zekanın kafasını karıştırmamak için son 20 kaydı alıyoruz.
                var sonKayitlar = (from m in _context.MesaiKayitlari
                                   join p in _context.Personeller on m.PersonelId equals p.Id
                                   orderby m.GirisZamani descending
                                   select new 
                                   {
                                       Ad = p.AdSoyad,
                                       Giris = m.GirisZamani,
                                       Cikis = m.CikisZamani
                                   }).Take(20).ToList();

                // 2. ADIM: VERİLERİ YAPAY ZEKANIN OKUYABİLECEĞİ BİR METNE ÇEVİR
                StringBuilder sirketVerisi = new StringBuilder();
                sirketVerisi.AppendLine("--- ŞİRKET GÜNCEL MESAİ VERİLERİ ---");
                
                if(sonKayitlar.Count == 0)
                {
                    sirketVerisi.AppendLine("Şu an sistemde hiç mesai kaydı bulunmuyor.");
                }
                else
                {
                    foreach(var k in sonKayitlar)
                    {
                        // Çıkış zamanı boşsa (null) adam hala içeridedir
                        string durum = k.Cikis.HasValue ? $"Çıkış Yaptı ({k.Cikis.Value.ToString("HH:mm")})" : "🟢 ŞU AN MESAİDE (Çalışıyor)";
                        sirketVerisi.AppendLine($"- Personel: {k.Ad}, Giriş: {k.Giris.ToString("dd.MM.yyyy HH:mm")}, Durum: {durum}");
                    }
                }
                sirketVerisi.AppendLine("------------------------------------");

                // 3. ADIM: APİ ANAHTARINI VE URL'Yİ AYARLA
                string apiKey = _configuration["GeminiApiKey"];
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey.Trim()}";

                // 4. ADIM: SİSTEM MESAJINI (PROMPT) OLUŞTUR VE VERİLERİ İÇİNE GİZLE
                string sistemMesaji = $@"Sen bu şirketin iç asistanı Copilot'sun. 
Aşağıda sana şirketteki personellerin en güncel mesai verilerini veriyorum. 
Kullanıcının sorularına sadece bu verilere dayanarak kısa, net ve patrona hitap eden bir dille cevap ver. 
Eğer soru mesai dışı genel bir soruysa normal yardımcı bir cevap ver.

{sirketVerisi.ToString()}

Patronun Sorusu: {istek.Mesaj}";

                // 5. ADIM: GOOGLE GEMINI'A GÖNDER
                var payload = new { contents = new[] { new { parts = new[] { new { text = sistemMesaji } } } } };
                using var client = new HttpClient();
                string jsonPayload = JsonSerializer.Serialize(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return Json(new { cevap = $"🚨 Google'dan Hata: {responseString}" });
                }

                using JsonDocument doc = JsonDocument.Parse(responseString);
                string aiCevap = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text").GetString() ?? "Cevap okunamadı.";

                return Json(new { cevap = aiCevap });
            }
            catch (Exception ex)
            {
                return Json(new { cevap = "Bir hata oluştu kanka: " + ex.Message });
            }
        }
    }
}