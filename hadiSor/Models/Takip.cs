using System.ComponentModel.DataAnnotations;

namespace hadiSor.Models
{
    public class Takip
    {
        [Key]
        public int Id { get; set; }
        public int TakipEdenId { get; set; }
        public int TakipEdilenId { get; set; }
        public bool IsOnayli { get; set; } = true;
    }
}