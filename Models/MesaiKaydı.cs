namespace PersonelTakipSistemi.Models
{
    public class MesaiKaydi
    {
        public int Id { get; set; }
        public int PersonelId { get; set; } // Hangi işçi?
        public DateTime GirisZamani { get; set; }
        // Çıkış zamanının yanındaki "?" işareti, başlangıçta boş (null) olabileceğini gösterir. Çünkü işçi henüz çıkış yapmamış olabilir.
        public DateTime? CikisZamani { get; set; } 
    }
}