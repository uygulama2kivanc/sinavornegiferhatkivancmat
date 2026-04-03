using System.ComponentModel.DataAnnotations;

namespace sinavornegiferhatkivancmat.Models
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Sifre { get; set; } = string.Empty;

        public string Rol { get; set; } = "User"; // Admin veya User
    }
}
