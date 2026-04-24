using System;

namespace raporlama_proje.EntityLayer
{
    public class Hammadde
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public DateTime Saat { get; set; }
        public string Kodu { get; set; }
        public string Adi { get; set; }
        public double TalepKg { get; set; }
        public double VerilenKg { get; set; }
        public double HataKg { get; set; }
        public int Sure { get; set; }
    }
}
