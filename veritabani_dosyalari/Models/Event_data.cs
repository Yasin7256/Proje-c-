using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    public class Event_data
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        public int MaxAttendees { get; set; }

        [Required]
        [StringLength(100)]
        public string Organizer { get; set; } = string.Empty;

        // Navigation property
        [ForeignKey("EventId")]
        public virtual Events Event { get; set; } = null!;
    }
} 