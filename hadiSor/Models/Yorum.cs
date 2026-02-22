using System.ComponentModel.DataAnnotations;

namespace hadiSor.Models
{
    public class Yorum
    {
        [Key]
        public int Id { get; set; }
        public int SoruId { get; set; }
        public int YorumYapanId { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime Tarih { get; set; } = DateTime.Now;

        // --- YENİ ÖZELLİK: ANONİM YORUM ---
        public bool IsAnonim { get; set; } = false;
    }
}