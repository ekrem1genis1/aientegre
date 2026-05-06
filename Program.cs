using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PersonelTakipSistemi.Data;

// Bu satırdan sadece 1 tane olmalı!
var builder = WebApplication.CreateBuilder(args); 
// Çerez (Cookie) ayarlarımız
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Giriş yapmamış biri gelirse buraya yönlendir
        options.Cookie.Name = "PersonelTakipCookie";
    });

// Bizim eklediğimiz veritabanı bağlantı kodu
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// (Aşağısı VS Code'un varsayılan olarak oluşturduğu kodlar, onlara dokunmuyoruz)
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();