using System;
using System.ComponentModel.DataAnnotations;

namespace hadiSor.Models
{
    public class Soru
    {
        [Key]
        public int Id { get; set; }

        public int SoranId { get; set; }     // Soruyu soran kullanıcı

        public int AliciId { get; set; }     // Sorunun sorulduğu profil

        public string Icerik { get; set; } = string.Empty;

        public string? Cevap { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public bool IsAnonim { get; set; } = false;

        // --- GİZLİLİK AYARI (Kim görecek?) ---
        public int GizlilikDerecesi { get; set; } = 0;

        // --- YORUM YETKİSİ (Soruya özel yetki) ---
        // 0:Herkes, 1:Takipçilerim, 2:Takip Ettiklerim, 3:Karşılıklı
        public int YorumYetkisi { get; set; } = 0;
    }
}