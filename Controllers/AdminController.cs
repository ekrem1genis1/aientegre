using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonelTakipSistemi.Data;
using PersonelTakipSistemi.Models;
using SelectPdf; // PDF Kütüphanemiz
using System;
using System.Linq;

namespace PersonelTakipSistemi.Controllers
{
    [Authorize(Roles = "Admin")] // KİLİT: Sadece Adminler girebilir
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // --- ADMİN PANELİ EKRANI ---
        public IActionResult Index()
        {
            var mesaiListesi = (from m in _context.MesaiKayitlari
                                join p in _context.Personeller on m.PersonelId equals p.Id
                                orderby m.GirisZamani descending 
                                select new AdminMesaiViewModel
                                {
                                    AdSoyad = p.AdSoyad,
                                    GirisZamani = m.GirisZamani,
                                    CikisZamani = m.CikisZamani
                                }).ToList();

            return View(mesaiListesi);
        }

        // --- PDF İNDİRME METODU ---
        public IActionResult PdfIndir()
        {
            // 1. Veritabanından güncel listeyi çekiyoruz
            var mesaiListesi = (from m in _context.MesaiKayitlari
                                join p in _context.Personeller on m.PersonelId equals p.Id
                                orderby m.GirisZamani descending
                                select new AdminMesaiViewModel
                                {
                                    AdSoyad = p.AdSoyad,
                                    GirisZamani = m.GirisZamani,
                                    CikisZamani = m.CikisZamani
                                }).ToList();

            // 2. PDF'in içinde görünecek HTML tasarımını hazırlıyoruz
            string html = @"
            <html>
            <head>
                <style>
                    body { font-family: Arial, sans-serif; margin: 40px; }
                    h2 { text-align: center; color: #333; }
                    table { width: 100%; border-collapse: collapse; margin-top: 20px; }
                    th, td { border: 1px solid #ddd; padding: 12px; text-align: center; }
                    th { background-color: #343a40; color: white; }
                    .devam { color: #d9534f; font-weight: bold; }
                </style>
            </head>
            <body>
                <h2>👔 Personel Mesai Raporu</h2>
                <p style='text-align:right;'>Rapor Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + @"</p>
                <table>
                    <tr>
                        <th>Personel Adı</th>
                        <th>Giriş Saati</th>
                        <th>Çıkış Saati</th>
                    </tr>";

            // 3. Verileri döngüyle tabloya ekliyoruz
            foreach (var item in mesaiListesi)
            {
                string cikisYazisi = item.CikisZamani.HasValue 
                    ? item.CikisZamani.Value.ToString("dd.MM.yyyy HH:mm") 
                    : "<span class='devam'>⏳ Mesaisi Devam Ediyor</span>";

                html += $@"
                    <tr>
                        <td><strong>{item.AdSoyad}</strong></td>
                        <td>{item.GirisZamani.ToString("dd.MM.yyyy HH:mm")}</td>
                        <td>{cikisYazisi}</td>
                    </tr>";
            }

            html += @"
                </table>
            </body>
            </html>";

            // 4. HTML'i PDF'e Çeviriyoruz
            HtmlToPdf converter = new HtmlToPdf();
            
            converter.Options.PdfPageSize = PdfPageSize.A4;
            converter.Options.MarginLeft = 20;
            converter.Options.MarginRight = 20;

            PdfDocument doc = converter.ConvertHtmlString(html);
            byte[] pdfBytes = doc.Save();
            doc.Close();

            // 5. PDF dosyasını indir
            return File(pdfBytes, "application/pdf", "Aylik_Mesai_Raporu.pdf");
        }
    }
}