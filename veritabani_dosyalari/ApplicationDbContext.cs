using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;

namespace EtkinlikBiletSatisSitesi.veritabani_dosyalari
{
    /// <summary>
    /// Veritabanı bağlamı sınıfı.
    /// Bu sınıf, Entity Framework Core ile veritabanı işlemlerini yönetir.
    /// IdentityDbContext'ten türetilerek kimlik doğrulama özelliklerini içerir.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        /// <summary>
        /// Veritabanı bağlamı yapıcı metodu.
        /// </summary>
        /// <param name="options">Veritabanı yapılandırma seçenekleri</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Etkinlikler tablosu
        /// Sistemdeki tüm etkinliklerin bilgilerini tutar
        /// </summary>
        public DbSet<Events> Events { get; set; }

        /// <summary>
        /// Etkinlik biletleri tablosu
        /// Her etkinlik için tanımlanan bilet türlerini tutar
        /// </summary>
        public DbSet<EventTickets> EventTickets { get; set; }

        /// <summary>
        /// Satılan biletler tablosu
        /// Müşterilere satılan biletlerin kayıtlarını tutar
        /// </summary>
        public DbSet<SoldTickets> SoldTickets { get; set; }

        /// <summary>
        /// Katılımcılar tablosu
        /// Etkinliklere katılan kişilerin bilgilerini tutar
        /// </summary>
        public DbSet<Attendees> Attendees { get; set; }

        /// <summary>
        /// Etkinlik verileri tablosu
        /// Etkinlikle ilgili ek verileri tutar
        /// </summary>
        public DbSet<Event_data> Event_data { get; set; }

        /// <summary>
        /// Veritabanı modelini oluştururken çalışan metot
        /// İlişkileri ve kısıtlamaları tanımlar
        /// </summary>
        /// <param name="modelBuilder">Model oluşturucu nesnesi</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Önce Identity tablolarını yapılandır
            base.OnModelCreating(modelBuilder);

            // Events - EventTickets ilişkisi
            modelBuilder.Entity<Events>()
                .HasMany(e => e.EventTickets)
                .WithOne(et => et.Event)
                .HasForeignKey(et => et.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Events - SoldTickets ilişkisi
            modelBuilder.Entity<Events>()
                .HasMany(e => e.SoldTickets)
                .WithOne(t => t.Event)
                .HasForeignKey(t => t.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            // EventTickets - SoldTickets ilişkisi
            modelBuilder.Entity<EventTickets>()
                .HasMany(et => et.SoldTickets)
                .WithOne(t => t.EventTicket)
                .HasForeignKey(t => t.EventTicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // Attendee - SoldTickets ilişkisi
            modelBuilder.Entity<Attendees>()
                .HasMany(a => a.SoldTickets)
                .WithOne(t => t.Attendee)
                .HasForeignKey(t => t.AttendeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Para birimi alanları için hassasiyet ayarı
            modelBuilder.Entity<EventTickets>()
                .Property(et => et.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<SoldTickets>()
                .Property(st => st.PaidAmount)
                .HasColumnType("decimal(18,2)");

            // Unique index tanımlamaları
            modelBuilder.Entity<SoldTickets>()
                .HasIndex(t => t.QRCode)
                .IsUnique();

            modelBuilder.Entity<Events>()
                .HasIndex(e => new { e.Name, e.Date })
                .IsUnique();
        }
    }
} 