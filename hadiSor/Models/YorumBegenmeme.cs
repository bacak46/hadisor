using System.ComponentModel.DataAnnotations;

namespace hadiSor.Models
{
    public class YorumBegenmeme
    {
        [Key]
        public int Id { get; set; }
        public int YorumId { get; set; }
        public int KullaniciId { get; set; }
    }
}