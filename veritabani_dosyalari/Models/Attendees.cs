using System.ComponentModel.DataAnnotations;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models
{
    public class Attendees
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        // Navigation property
        public virtual ICollection<SoldTickets> SoldTickets { get; set; } = new List<SoldTickets>();
    }
} 