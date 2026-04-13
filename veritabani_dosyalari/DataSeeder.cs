using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;
using EtkinlikBiletSatisSitesi.Services;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari
{
    /// <summary>
    /// Örnek verileri veritabanına ekleyen sınıf
    /// </summary>
    public static class DataSeeder
    {
        /// <summary>
        /// Veritabanına örnek veriler ekler
        /// </summary>
        public static async Task SeedData(ApplicationDbContext context, ImageService? imageService = null)
        {
            if (!context.Events.Any())
            {
                var events = new List<Events>
                {
                    new Events
                    {
                        Name = "Bahar Şenliği 2026",
                        Description = "Üniversitemizin geleneksel Bahar Şenliği bu yıl da büyük coşkuyla kutlanıyor! Konserler, yemek stantları, kulüp gösterileri ve çok daha fazlası sizi bekliyor.",
                        Date = DateTime.Now.AddDays(30),
                        Location = "Üniversite Ana Kampüsü, Açık Hava Sahnesi",
                        ImageUrl = "/images/events/placeholder.svg",
                        Category = "Festival",
                        Organizer = "Öğrenci Konseyi",
                        MaxAttendees = 3000,
                        StartTime = new TimeSpan(12, 0, 0), // 12:00
                        Duration = (int)10.0, // 10 saat
                        SeatMap = "{\"A1\":\"VIP\",\"A2\":\"VIP\",\"B1\":\"Normal\",\"B2\":\"Normal\",\"C1\":\"Öğrenci\"}",
                        AgeRestriction = 0,
                        AdditionalInfo = "Öğrenci kimliğinizle ücretsiz giriş imkânı! Stant başvuruları için öğrenci konseyi ile iletişime geçin.",
                        IsActive = true
                    },
                    new Events
                    {
                        Name = "Kariyer Günleri 2026",
                        Description = "Türkiye'nin önde gelen şirketleri kampüsümüzde! Staj ve iş fırsatları için CV'nizi hazırlayın, sektör profesyonelleriyle tanışın.",
                        Date = DateTime.Now.AddDays(15),
                        Location = "Mühendislik Fakültesi Konferans Salonu",
                        ImageUrl = "/images/events/placeholder.svg",
                        Category = "Konferans",
                        Organizer = "Kariyer Merkezi",
                        MaxAttendees = 800,
                        StartTime = new TimeSpan(9, 0, 0), // 09:00
                        Duration = (int)9.0, // 9 saat
                        AdditionalInfo = "Etkinlik 09:00-18:00 arası devam edecektir. CV workshopları da düzenlenecektir.",
                        IsActive = true
                    },
                    new Events
                    {
                        Name = "Algoritma Zirvesi",
                        Description = "Algoritma tasarımı, veri yapıları ve rekabetçi programlama üzerine uzman konuşmacılı bir teknik zirve. ACM topluluğunun yıldız etkinliği!",
                        Date = DateTime.Now.AddDays(7),
                        Location = "Bilgisayar Mühendisliği Binası, Amfi 1",
                        ImageUrl = "/images/events/placeholder.svg",
                        Category = "Teknik Seminer",
                        Organizer = "ACM Öğrenci Topluluğu",
                        MaxAttendees = 300,
                        StartTime = new TimeSpan(13, 0, 0), // 13:00
                        Duration = (int)4, // 4 saat
                        AgeRestriction = 0,
                        SeatMap = "{\"A1\":\"VIP\",\"A2\":\"VIP\",\"B1\":\"Normal\",\"B2\":\"Normal\"}",
                        AdditionalInfo = "Kodlama yarışması katılımcıları için ödüller mevcut. Laptop getirmeniz önerilir.",
                        IsActive = true
                    },
                    new Events
                    {
                        Name = "Tiyatro Kulübü: Bekllerken",
                        Description = "Samuel Beckett'in dünyaca ünlü eseri 'Godot'yu Beklerken' tiyatro kulübümüzün yorumuyla sahnede! Çarpıcı kostümler ve yaratıcı sahne tasarımı.",
                        Date = DateTime.Now.AddDays(45),
                        Location = "Güzel Sanatlar Fakültesi Tiyatro Sahnes",
                        ImageUrl = "/images/events/placeholder.svg",
                        Category = "Tiyatro",
                        Organizer = "Tiyatro Kulübü",
                        MaxAttendees = 250,
                        StartTime = new TimeSpan(19, 0, 0), // 19:00
                        Duration = (int)2, // 2 saat
                        SeatMap = "{\"A1\":\"VIP\",\"A2\":\"VIP\",\"B1\":\"Normal\",\"B2\":\"Normal\"}",
                        AdditionalInfo = "Aralıklı oynanacaktır. Giriş kapıları 18:30'da açılacaktır.",
                        IsActive = true
                    },
                    new Events
                    {
                        Name = "Sağlıklı Kampüs Festivali",
                        Description = "Yoga, mindfulness, beslenme workshopları, spor aktiviteleri ve sağlıklı gıda stantlarıyla dolu bir gün! Sağlıklı bir kampüs yaşamı için.",
                        Date = DateTime.Now.AddDays(20),
                        Location = "Kampüs Spor Kompleksi ve Açık Alanlar",
                        ImageUrl = "/images/events/placeholder.svg",
                        Category = "Sağlık & Spor",
                        Organizer = "Spor Bilimleri Kulübü",
                        MaxAttendees = 1000,
                        StartTime = new TimeSpan(9, 0, 0), // 09:00
                        Duration = (int)8, // 8 saat
                        AdditionalInfo = "Tüm gün sürecek etkinlikte sağlıklı yiyecek ve içecek stantları bulunacaktır. Rahat kıyafet tavsiye edilir.",
                        IsActive = true
                    }
                };

                // Eğer ImageService varsa, görselleri indir
                if (imageService != null)
                {
                    foreach (var evt in events)
                    {
                        evt.ImageUrl = await imageService.DownloadEventImage(evt.Name, evt.Category) ?? evt.ImageUrl;
                    }
                }

                foreach (var evt in events)
                {
                    // Her etkinlik için bilet türleri oluştur
                    evt.EventTickets = new List<EventTickets>
                    {
                        new EventTickets
                        {
                            EventId = evt.Id,
                            TicketType = "VIP",
                            Price = 1000M,
                            TotalTickets = 50,
                            SoldTicketsCount = 0,
                            Description = "VIP bilet sahipleri için özel ayrıcalıklar",
                            Perks = "Meet & Greet, Özel oturma alanı",
                            IsOnSale = true,
                            SaleStartDate = DateTime.Now,
                            SaleEndDate = evt.Date.AddDays(-1)
                        },
                        new EventTickets
                        {
                            EventId = evt.Id,
                            TicketType = "Normal",
                            Price = 500M,
                            TotalTickets = 200,
                            SoldTicketsCount = 0,
                            Description = "Normal bilet",
                            Perks = "Standart giriş",
                            IsOnSale = true,
                            SaleStartDate = DateTime.Now,
                            SaleEndDate = evt.Date.AddDays(-1)
                        },
                        new EventTickets
                        {
                            EventId = evt.Id,
                            TicketType = "Öğrenci",
                            Price = 300M,
                            TotalTickets = 100,
                            SoldTicketsCount = 0,
                            Description = "Öğrenci bileti (Öğrenci kimliği gereklidir)",
                            Perks = "Standart giriş",
                            IsOnSale = true,
                            SaleStartDate = DateTime.Now,
                            SaleEndDate = evt.Date.AddDays(-1)
                        }
                    };

                    context.Events.Add(evt);
                }

                await context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Etkinlik görsellerini günceller
        /// </summary>
        public static async Task UpdateEventImages(ApplicationDbContext context)
        {
            var events = await context.Events.ToListAsync();
            foreach (var evt in events)
            {
                // Etkinlik adına göre resim dosyasını bul
                var imageName = $"event_{evt.Id}_{evt.Name.ToLower().Replace(" ", "_")}.jpg";
                var imagePath = Path.Combine("wwwroot", "images", "events", imageName);

                if (File.Exists(imagePath))
                {
                    evt.ImageUrl = $"/images/events/{imageName}";
                }
            }

            await context.SaveChangesAsync();
        }
    }
} 