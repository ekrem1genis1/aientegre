using Microsoft.EntityFrameworkCore;
using PersonelTakipSistemi.Models;

namespace PersonelTakipSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Veritabanındaki Tablolarımız
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<MesaiKaydi> MesaiKayitlari { get; set; }
    }
}