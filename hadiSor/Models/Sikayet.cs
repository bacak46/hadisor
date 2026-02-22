using System;

namespace hadiSor.Models
{
    public class Sikayet
    {
        public int Id { get; set; }
        public int IcerikId { get; set; } // Şikayet edilen Soru veya Yorumun ID'si
        public string Tip { get; set; } = ""; // "soru" veya "yorum"
        public string Neden { get; set; } = ""; // Şikayet sebebi
        public int SikayetEdenId { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}