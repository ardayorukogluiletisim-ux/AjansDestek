using System.ComponentModel.DataAnnotations;

namespace AjansDestek.Models
{
    public class TalepNotu
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Metin { get; set; } = "";

        public DateTime Tarih { get; set; } = DateTime.Now;

        public int TeklifTalebiId { get; set; }

        public TeklifTalebi? TeklifTalebi { get; set; }
    }
}