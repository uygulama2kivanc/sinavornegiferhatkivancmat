using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sinavornegiferhatkivancmat.Models
{
    public class Profil
    {
        [Key]
        public int Id { get; set; }

        public int KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Eposta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        public string Adres { get; set; } = string.Empty;

        public string? FotografYolu { get; set; }
    }
}
