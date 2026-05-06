using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonelTakipSistemi.Data;
using PersonelTakipSistemi.Models;
using System.Security.Claims;

namespace PersonelTakipSistemi.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // --- KAYIT OL ---
        public IActionResult KayitOl() => View();

        [HttpPost]
        public IActionResult KayitOl(Personel p)
        {
            p.Rol = "Isci"; // Başlangıçta herkes işçi
            _context.Personeller.Add(p);
            _context.SaveChanges();
            TempData["Mesaj"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        // --- GİRİŞ YAP ---
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            var user = _context.Personeller.FirstOrDefault(x => x.Email == email && x.Sifre == sifre);

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.AdSoyad),
                    new Claim(ClaimTypes.Role, user.Rol) // Rolü çereze ekliyoruz
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "E-posta veya şifre hatalı!";
            return View();
        }

        // --- ÇIKIŞ YAP ---
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // --- GİZLİ ADMİN YAPMA HİLESİ ---
        [Authorize]
        public IActionResult YapBeniAdmin()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int userId = int.Parse(userIdString);
            
            var user = _context.Personeller.Find(userId);
            if(user != null)
            {
                user.Rol = "Admin";
                _context.SaveChanges();
                return Content("Tebrikler kanka, artık Patron sensin! 👑 LÜTFEN ŞİMDİ SİTEDEN ÇIKIŞ YAP VE TEKRAR GİRİŞ YAP.");
            }
            return Content("Bir hata oluştu.");
        }
    }
}