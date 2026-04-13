using System.ComponentModel.DataAnnotations;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    /// <summary>
    /// Etkinlik katılımcısı modeli
    /// Etkinliklere katılan kişilerin bilgilerini tutar
    /// </summary>
    public class Attendee
    {
        public Attendee()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Tickets = new List<SoldTickets>();
        }

        /// <summary>
        /// Katılımcı ID
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Katılımcının adı
        /// </summary>
        [Required(ErrorMessage = "Ad alanı zorunludur")]
        [Display(Name = "Ad")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad en az 2, en fazla 50 karakter olabilir")]
        public string FirstName { get; set; }

        /// <summary>
        /// Katılımcının soyadı
        /// </summary>
        [Required(ErrorMessage = "Soyad alanı zorunludur")]
        [Display(Name = "Soyad")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad en az 2, en fazla 50 karakter olabilir")]
        public string LastName { get; set; }

        /// <summary>
        /// Katılımcının e-posta adresi
        /// </summary>
        [Required(ErrorMessage = "E-posta alanı zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [Display(Name = "E-posta")]
        [StringLength(100)]
        public string Email { get; set; }

        /// <summary>
        /// Katılımcının telefon numarası
        /// </summary>
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string? Phone { get; set; }

        /// <summary>
        /// Katılımcının satın aldığı biletler
        /// </summary>
        public virtual ICollection<SoldTickets> Tickets { get; set; }

        /// <summary>
        /// Katılımcının tam adını döndüren yardımcı özellik
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";
    }
} 