namespace hadiSor.Models
{
    public class Bildirim
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        // Mesaj null gelirse dükkan devrilmesin diye boş değer atıyoruz
        public string Mesaj { get; set; } = string.Empty;

        // Hata mesajınızdaki isme (OkunduMu) göre güncelledik
        public bool OkunduMu { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}