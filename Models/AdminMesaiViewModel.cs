using System;

namespace PersonelTakipSistemi.Models
{
    public class AdminMesaiViewModel
    {
        public string AdSoyad { get; set; } = string.Empty;
        public DateTime GirisZamani { get; set; }
        public DateTime? CikisZamani { get; set; }
    }
}