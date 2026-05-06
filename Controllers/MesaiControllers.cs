using Microsoft.AspNetCore.Authorization; // Güvenlik kilidi için eklendi
using Microsoft.AspNetCore.Mvc;
using PersonelTakipSistemi.Data;
using PersonelTakipSistemi.Models;
using System;
using System.Linq;
using System.Security.Claims; // Kullanıcı bilgilerini okumak için eklendi

namespace PersonelTakipSistemi.Controllers
{
    [Authorize] // DİKKAT: Artık sadece giriş yapanlar bu işlemleri yapabilir!
    public class MesaiController : Controller
    {
        private readonly AppDbContext _context;

        public MesaiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult GirisYap()
        {
            // BÜYÜK DEĞİŞİM BURADA: Sisteme giren kişinin gerçek ID'sini alıyoruz!
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int aktifPersonelId = int.Parse(userIdString);

            var acikMesai = _context.MesaiKayitlari
                .FirstOrDefault(m => m.PersonelId == aktifPersonelId && m.CikisZamani == null);

            if (acikMesai != null)
            {
                TempData["Hata"] = "Zaten açık bir mesainiz var! Önce çıkış yapmalısınız.";
                return RedirectToAction("Index", "Home");
            }

            var yeniKayit = new MesaiKaydi
            {
                PersonelId = aktifPersonelId,
                GirisZamani = DateTime.Now
            };

            _context.MesaiKayitlari.Add(yeniKayit);
            _context.SaveChanges();

            TempData["Mesaj"] = $"Mesai başarıyla başlatıldı: {yeniKayit.GirisZamani.ToString("HH:mm:ss")}";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult CikisYap()
        {
            // Yine giriş yapan kişinin ID'sini alıyoruz
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int aktifPersonelId = int.Parse(userIdString);

            var acikMesai = _context.MesaiKayitlari
                .FirstOrDefault(m => m.PersonelId == aktifPersonelId && m.CikisZamani == null);

            if (acikMesai == null)
            {
                TempData["Hata"] = "Şu an açık bir mesainiz yok! Önce giriş yapmalısınız.";
                return RedirectToAction("Index", "Home");
            }

            acikMesai.CikisZamani = DateTime.Now;
            _context.SaveChanges();

            TempData["Mesaj"] = $"Mesai başarıyla bitirildi: {acikMesai.CikisZamani.Value.ToString("HH:mm:ss")}";
            return RedirectToAction("Index", "Home");
        }
    }
}