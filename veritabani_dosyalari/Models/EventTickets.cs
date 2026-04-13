using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    /// <summary>
    /// Etkinlik bilet türleri modeli
    /// Her etkinlik için farklı bilet türlerini tanımlar
    /// </summary>
    public class EventTickets
    {
        public EventTickets()
        {
            TicketType = string.Empty;
            Description = string.Empty;
            Perks = string.Empty;
            Event = null!;
            SoldTickets = new List<SoldTickets>();
        }

        /// <summary>
        /// Bilet türü ID
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// İlişkili etkinlik ID
        /// </summary>
        [Required(ErrorMessage = "Etkinlik seçimi zorunludur")]
        public int EventId { get; set; }

        /// <summary>
        /// Bilet türü (VIP, Normal, Öğrenci vb.)
        /// </summary>
        [Required(ErrorMessage = "Bilet türü zorunludur")]
        [Display(Name = "Bilet Türü")]
        [StringLength(50)]
        public string TicketType { get; set; }

        /// <summary>
        /// Bilet fiyatı
        /// </summary>
        [Required(ErrorMessage = "Fiyat zorunludur")]
        [Display(Name = "Fiyat")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100000, ErrorMessage = "Fiyat 0-100000 TL arasında olmalıdır")]
        public decimal Price { get; set; }

        /// <summary>
        /// Toplam bilet sayısı
        /// </summary>
        [Required(ErrorMessage = "Toplam bilet sayısı zorunludur")]
        [Display(Name = "Toplam Bilet")]
        [Range(1, 100000, ErrorMessage = "Toplam bilet sayısı 1-100000 arasında olmalıdır")]
        public int TotalTickets { get; set; }

        /// <summary>
        /// Satılan bilet sayısı
        /// </summary>
        [Display(Name = "Satılan Bilet")]
        public int SoldTicketsCount { get; set; }

        /// <summary>
        /// Bilet açıklaması
        /// </summary>
        [Required(ErrorMessage = "Açıklama zorunludur")]
        [Display(Name = "Açıklama")]
        [StringLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// Bilet avantajları
        /// </summary>
        [Required(ErrorMessage = "Avantajlar zorunludur")]
        [Display(Name = "Avantajlar")]
        [StringLength(500)]
        public string Perks { get; set; }

        /// <summary>
        /// Satışta mı?
        /// </summary>
        [Display(Name = "Satışta")]
        public bool IsOnSale { get; set; }

        /// <summary>
        /// Satış başlangıç tarihi
        /// </summary>
        [Required(ErrorMessage = "Satış başlangıç tarihi zorunludur")]
        [Display(Name = "Satış Başlangıç")]
        public DateTime SaleStartDate { get; set; }

        /// <summary>
        /// Satış bitiş tarihi
        /// </summary>
        [Required(ErrorMessage = "Satış bitiş tarihi zorunludur")]
        [Display(Name = "Satış Bitiş")]
        public DateTime SaleEndDate { get; set; }

        /// <summary>
        /// İlişkili etkinlik
        /// </summary>
        [ForeignKey("EventId")]
        public virtual Events Event { get; set; }

        /// <summary>
        /// Bu bilet türünden satılan biletler
        /// </summary>
        public virtual ICollection<SoldTickets> SoldTickets { get; set; }

        /// <summary>
        /// Kalan bilet sayısını hesaplayan yardımcı özellik
        /// </summary>
        public int AvailableTickets => TotalTickets - SoldTicketsCount;
    }
} 