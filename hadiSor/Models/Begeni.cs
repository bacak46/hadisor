using System.ComponentModel.DataAnnotations;

namespace hadiSor.Models
{
    public class Begeni
    {
        [Key]
        public int Id { get; set; }
        public int SoruId { get; set; }     // Hangi soru beğenildi?
        public int KullaniciId { get; set; } // Kim beğendi?
    }
}