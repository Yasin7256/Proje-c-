using System.ComponentModel.DataAnnotations;

namespace EtkinlikBiletSatisSitesi.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta adresi zorunludur")]
        [Display(Name = "Kullanıcı Adı veya E-posta")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur")]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; } = true;
    }
} 