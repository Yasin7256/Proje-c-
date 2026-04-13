using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    /// <summary>
    /// Kullanıcı modeli.
    /// ASP.NET Core Identity'nin IdentityUser sınıfından türetilmiştir.
    /// Sistemdeki kullanıcıların özelliklerini ve bilgilerini tutar.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Address = string.Empty;
            City = string.Empty;
            Country = string.Empty;
            Tickets = new List<SoldTickets>();
        }

        /// <summary>
        /// Kullanıcının adı
        /// </summary>
        [Required(ErrorMessage = "Kullanıcı adı zorunludur")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı en az 3, en fazla 50 karakter olabilir")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Kullanıcı adı sadece harf, rakam ve alt çizgi içerebilir")]
        public override string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının adı
        /// </summary>
        [Required(ErrorMessage = "Ad alanı zorunludur")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad en az 2, en fazla 50 karakter olabilir")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; }

        /// <summary>
        /// Kullanıcının soyadı
        /// </summary>
        [Required(ErrorMessage = "Soyad alanı zorunludur")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad en az 2, en fazla 50 karakter olabilir")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; }

        /// <summary>
        /// Kullanıcının doğum tarihi
        /// </summary>
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Kullanıcının adresi
        /// </summary>
        [StringLength(200, ErrorMessage = "Adres en fazla 200 karakter olabilir")]
        [Display(Name = "Adres")]
        public string? Address { get; set; }

        /// <summary>
        /// Kullanıcının şehri
        /// </summary>
        [StringLength(50, ErrorMessage = "Şehir en fazla 50 karakter olabilir")]
        [Display(Name = "Şehir")]
        public string? City { get; set; }

        /// <summary>
        /// Kullanıcının ülkesi
        /// </summary>
        [StringLength(50, ErrorMessage = "Ülke en fazla 50 karakter olabilir")]
        [Display(Name = "Ülke")]
        public string? Country { get; set; }

        /// <summary>
        /// Kullanıcının yönetici olup olmadığı
        /// </summary>
        [Display(Name = "Yönetici")]
        public bool IsAdmin { get; set; }

        /// <summary>
        /// Kullanıcının kayıt tarihi
        /// </summary>
        [Display(Name = "Kayıt Tarihi")]
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Kullanıcının son giriş tarihi
        /// </summary>
        [Display(Name = "Son Giriş")]
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Kullanıcının hesabının aktif olup olmadığı
        /// </summary>
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Kullanıcının satın aldığı biletler
        /// </summary>
        public virtual ICollection<SoldTickets> Tickets { get; set; }

        /// <summary>
        /// Kullanıcının tam adını döndüren yardımcı metot
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";
    }
} 