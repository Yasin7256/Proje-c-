using System.ComponentModel.DataAnnotations;

namespace EtkinlikBiletSatisSitesi.Models.ViewModels
{
    public class BuyTicketViewModel
    {
        public int EventTicketId { get; set; }
        // Readonly properties for display
        public string TicketType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventStartDate { get; set; } = DateTime.Now;
        public string EventLocation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ödeme yöntemi seçiniz")]
        [Display(Name = "Ödeme Yöntemi")]
        public string PaymentMethod { get; set; } = string.Empty;

        // Credit Card Fields
        [Display(Name = "Kart Üzerindeki İsim")]
        [StringLength(100, ErrorMessage = "Kart üzerindeki isim en fazla 100 karakter olabilir")]
        public string? CardHolderName { get; set; }

        [Display(Name = "Kart Numarası")]
        [StringLength(19, MinimumLength = 16, ErrorMessage = "Kart numarası 16 haneli olmalıdır")]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Geçerli bir kart numarası giriniz")]
        public string? CardNumber { get; set; }

        [Display(Name = "Son Kullanma Ayı")]
        [Range(1, 12, ErrorMessage = "Geçerli bir ay seçiniz")]
        public int? ExpiryMonth { get; set; }

        [Display(Name = "Son Kullanma Yılı")]
        [Range(25, 99, ErrorMessage = "Geçerli bir yıl seçiniz")]
        public int? ExpiryYear { get; set; }

        [Display(Name = "CVV")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "CVV 3 haneli olmalıdır")]
        [RegularExpression(@"^\d{3}$", ErrorMessage = "Geçerli bir CVV giriniz")]
        public string? CVV { get; set; }

        // Common Fields
        [Required(ErrorMessage = "Telefon numarası zorunludur")]
        [Display(Name = "Telefon")]
        [RegularExpression(@"^5[0-9]{9}$", ErrorMessage = "Geçerli bir Türk telefon numarası giriniz (5XX XXX XX XX)")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Telefon numarası 10 haneli olmalıdır")]
        public string Phone { get; set; } = string.Empty;

        // Cash on Delivery Fields
        [Display(Name = "Adres")]
        [StringLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir")]
        public string? DeliveryAddress { get; set; }
    }
}