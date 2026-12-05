using System.ComponentModel.DataAnnotations;

namespace AjansDestek.Models
{
    public class TeklifTalebi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
        [Display(Name = "E-posta")]
        public string Eposta { get; set; } = "";

        [Phone(ErrorMessage = "Geçerli bir telefon girin.")]
        public string? Telefon { get; set; }

        [Required(ErrorMessage = "Hizmet türü seçin.")]
        [Display(Name = "Hizmet Türü")]
        public string HizmetTuru { get; set; } = "";

        [Display(Name = "Bütçe Aralığı")]
        public string? ButceAraligi { get; set; }

        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(1000)]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; } = "";

        [StringLength(20)]
        public string? TakipKodu { get; set; }

        public string Durum { get; set; } = "Yeni";

        [DataType(DataType.Date)]
        public DateTime? TeslimTarihi { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public List<TalepNotu> Notlar { get; set; } = new();
    }
}