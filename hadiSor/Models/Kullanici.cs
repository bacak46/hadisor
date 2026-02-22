using System.ComponentModel.DataAnnotations;

namespace hadiSor.Models
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        public string KullaniciAdi { get; set; } = "";

        public string Sifre { get; set; } = "";

        public string? Biyografi { get; set; }

        public string? ProfilResmi { get; set; }

        public int GizlilikDerecesi { get; set; } = 0;

        public bool IsMaviTik { get; set; } = false;

        public int YorumGizlilik { get; set; } = 0;

        public string GizliSlogan { get; set; } = "";

        // --- YENİ MÜHÜR: YAŞ SINIRI ---
        public DateTime DogumTarihi { get; set; }

        // --- YASAL KAYIT MÜHÜRLERİ (Loglama) ---
        public string? KayitIP { get; set; }        // İlk kayıt olunan IP
        public string? SonGirisIP { get; set; }     // En son giriş yapılan IP
        public DateTime? SonGirisTarihi { get; set; } // En son giriş zamanı
    }
}