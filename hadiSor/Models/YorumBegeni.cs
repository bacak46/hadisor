using System.ComponentModel.DataAnnotations;

namespace hadiSor.Models
{
    public class YorumBegeni
    {
        [Key]
        public int Id { get; set; }
        public int YorumId { get; set; }     // Hangi yorum beğenildi?
        public int KullaniciId { get; set; } // Kim beğendi?
    }
}