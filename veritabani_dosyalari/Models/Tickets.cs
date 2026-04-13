using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    public class Tickets
    {
        [Key]
        public int TicketId { get; set; }

        [Required]
        [ForeignKey("EventTicket")]
        public int EventTicketId { get; set; }

        [Required]
        [ForeignKey("Attendee")]
        public int AttendeeId { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        // Navigation properties
        public EventTickets EventTicket { get; set; } = null!;
        public Attendees Attendee { get; set; } = null!;
    }
} 