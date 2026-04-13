using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    /// <summary>
    /// Etkinlik modeli
    /// Sistemdeki tüm etkinliklerin bilgilerini tutar
    /// </summary>
    public class Events
    {
        public Events()
        {
            Name = string.Empty;
            Description = string.Empty;
            Location = string.Empty;
            ImageUrl = "/images/events/placeholder.svg";
            Category = string.Empty;
            Organizer = string.Empty;
            SeatMap = "{}";
            AdditionalInfo = string.Empty;
            EventTickets = new List<EventTickets>();
            SoldTickets = new List<SoldTickets>();
        }

        /// <summary>
        /// Etkinlik ID
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Etkinlik adı
        /// </summary>
        [Required(ErrorMessage = "Etkinlik adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Etkinlik adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Etkinlik Adı")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Etkinlik açıklaması
        /// </summary>
        [Required(ErrorMessage = "Etkinlik açıklaması zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Etkinlik tarihi
        /// </summary>
        [Required(ErrorMessage = "Etkinlik tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Tarih")]
        public DateTime Date { get; set; }

        /// <summary>
        /// Etkinlik konumu
        /// </summary>
        [Required(ErrorMessage = "Etkinlik konumu zorunludur.")]
        [Display(Name = "Konum")]
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Etkinlik görseli URL'i
        /// </summary>
        [Display(Name = "Görsel URL")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Etkinlik kategorisi
        /// </summary>
        [Required(ErrorMessage = "Etkinlik kategorisi zorunludur.")]
        [Display(Name = "Kategori")]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Etkinlik organizatörü
        /// </summary>
        [Required(ErrorMessage = "Etkinlik organizatörü zorunludur.")]
        [Display(Name = "Organizatör")]
        public string Organizer { get; set; } = string.Empty;

        /// <summary>
        /// Maksimum katılımcı sayısı
        /// </summary>
        [Required(ErrorMessage = "Maksimum katılımcı sayısı zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Maksimum katılımcı sayısı 1'den büyük olmalıdır.")]
        [Display(Name = "Maksimum Katılımcı")]
        public int MaxAttendees { get; set; }

        /// <summary>
        /// Etkinlik başlangıç saati
        /// </summary>
        [Required(ErrorMessage = "Etkinlik başlangıç saati zorunludur.")]
        [DataType(DataType.Time)]
        [Display(Name = "Başlangıç Saati")]
        public TimeSpan StartTime { get; set; }

        /// <summary>
        /// Etkinlik süresi (saat)
        /// </summary>
        [Required(ErrorMessage = "Etkinlik süresi zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Etkinlik süresi 1'den büyük olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int Duration { get; set; }

        /// <summary>
        /// Oturma planı (JSON formatında)
        /// </summary>
        [Display(Name = "Koltuk Haritası")]
        public string? SeatMap { get; set; }

        /// <summary>
        /// Yaş sınırı
        /// </summary>
        [Display(Name = "Yaş Sınırı")]
        public int? AgeRestriction { get; set; }

        /// <summary>
        /// Ek bilgiler
        /// </summary>
        [Display(Name = "Ek Bilgiler")]
        public string? AdditionalInfo { get; set; }

        /// <summary>
        /// Etkinlik aktif mi?
        /// </summary>
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Etkinlik bilet türleri
        /// </summary>
        public virtual ICollection<EventTickets> EventTickets { get; set; } = new List<EventTickets>();

        /// <summary>
        /// Satılan biletler
        /// </summary>
        public virtual ICollection<SoldTickets> SoldTickets { get; set; } = new List<SoldTickets>();

        public virtual Event_data? EventData { get; set; }
    }
} 