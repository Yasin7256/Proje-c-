using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    /// <summary>
    /// Satılan biletlerin bilgilerini tutan model sınıfı.
    /// Her satılan bilet için detaylı bilgiler ve ilişkiler burada tutulur.
    /// </summary>
    public class SoldTickets
    {
        public SoldTickets()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Email = string.Empty;
            QRCode = Guid.NewGuid().ToString();
            Event = null!;
            EventTicket = null!;
            Attendee = null!;
        }

        /// <summary>
        /// Satılan biletin benzersiz kimlik numarası
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// İlişkili etkinliğin ID'si
        /// </summary>
        [Required(ErrorMessage = "Etkinlik seçimi zorunludur")]
        public int EventId { get; set; }

        /// <summary>
        /// İlişkili bilet türünün ID'si
        /// </summary>
        [Required(ErrorMessage = "Bilet türü seçimi zorunludur")]
        public int EventTicketId { get; set; }

        /// <summary>
        /// Bilet sahibinin benzersiz kimlik numarası
        /// </summary>
        [Required(ErrorMessage = "Katılımcı bilgisi zorunludur")]
        public int AttendeeId { get; set; }

        /// <summary>
        /// Bilet sahibinin adı
        /// </summary>
        [Required(ErrorMessage = "Ad alanı zorunludur")]
        [Display(Name = "Ad")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad en az 2, en fazla 50 karakter olabilir")]
        public string FirstName { get; set; }

        /// <summary>
        /// Bilet sahibinin soyadı
        /// </summary>
        [Required(ErrorMessage = "Soyad alanı zorunludur")]
        [Display(Name = "Soyad")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad en az 2, en fazla 50 karakter olabilir")]
        public string LastName { get; set; }

        /// <summary>
        /// Bilet sahibinin e-posta adresi
        /// </summary>
        [Required(ErrorMessage = "E-posta adresi zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [Display(Name = "E-posta")]
        [StringLength(100)]
        public string Email { get; set; }

        /// <summary>
        /// Bilet sahibinin telefon numarası
        /// </summary>
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz")]
        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string? Phone { get; set; }

        /// <summary>
        /// Biletin satın alınma tarihi
        /// </summary>
        [Required(ErrorMessage = "Satın alma tarihi zorunludur")]
        [Display(Name = "Satın Alma Tarihi")]
        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Bilet için ödenen tutar
        /// </summary>
        [Required(ErrorMessage = "Ödenen tutar zorunludur")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Ödenen Tutar")]
        [Range(0, 100000, ErrorMessage = "Ödenen tutar 0-100000 TL arasında olmalıdır")]
        public decimal PaidAmount { get; set; }

        /// <summary>
        /// Biletin benzersiz QR kodu
        /// </summary>
        [Required(ErrorMessage = "QR kod zorunludur")]
        [Display(Name = "QR Kod")]
        [StringLength(100)]
        public string QRCode { get; set; }

        /// <summary>
        /// Seçilen koltuk numarası (varsa)
        /// </summary>
        [Display(Name = "Koltuk Numarası")]
        [StringLength(20)]
        public string? SeatNumber { get; set; }

        /// <summary>
        /// Biletin kullanılıp kullanılmadığı
        /// </summary>
        [Display(Name = "Kullanıldı")]
        public bool IsUsed { get; set; }

        /// <summary>
        /// Biletin kullanılma tarihi
        /// </summary>
        [Display(Name = "Kullanılma Tarihi")]
        public DateTime? UsedDate { get; set; }

        /// <summary>
        /// Biletin iptal edilip edilmediği
        /// </summary>
        [Display(Name = "İptal Edildi")]
        public bool IsCancelled { get; set; }

        /// <summary>
        /// Biletin iptal edilme tarihi
        /// </summary>
        [Display(Name = "İptal Tarihi")]
        public DateTime? CancellationDate { get; set; }

        /// <summary>
        /// Biletin iptal edilme nedeni
        /// </summary>
        [Display(Name = "İptal Nedeni")]
        [StringLength(500)]
        public string? CancellationReason { get; set; }

        /// <summary>
        /// Ödeme yöntemi
        /// </summary>
        [Display(Name = "Ödeme Yöntemi")]
        [StringLength(50)]
        public string? PaymentMethod { get; set; }

        /// <summary>
        /// Ödeme durumu
        /// </summary>
        [Display(Name = "Ödeme Durumu")]
        [StringLength(50)]
        public string? PaymentStatus { get; set; }

        /// <summary>
        /// Teslimat adresi (Kapıda ödeme için)
        /// </summary>
        [Display(Name = "Teslimat Adresi")]
        [StringLength(500)]
        public string? DeliveryAddress { get; set; }

        /// <summary>
        /// İlişkili etkinlik
        /// </summary>
        [ForeignKey("EventId")]
        public virtual Events Event { get; set; }

        /// <summary>
        /// İlişkili bilet türü
        /// </summary>
        [ForeignKey("EventTicketId")]
        public virtual EventTickets EventTicket { get; set; }

        /// <summary>
        /// İlişkili bilet sahibi
        /// </summary>
        [ForeignKey("AttendeeId")]
        public virtual Attendees Attendee { get; set; }

        /// <summary>
        /// Bilet sahibinin tam adını döndüren yardımcı özellik
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// Bilet sahibinin uygulama kullanıcısı ID'si
        /// </summary>
        public string? ApplicationUserId { get; set; }

        /// <summary>
        /// İlişkili uygulama kullanıcısı
        /// </summary>
        public ApplicationUser? ApplicationUser { get; set; }
    }
} 