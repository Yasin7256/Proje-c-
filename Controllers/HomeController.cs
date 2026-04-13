using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EtkinlikBiletSatisSitesi.Models;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletSatisSitesi.Controllers
{
    /// <summary>
    /// Ana sayfa ve genel işlemleri yöneten controller sınıfı.
    /// Ziyaretçilerin ilk karşılaştığı sayfaları ve genel işlemleri yönetir.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Controller yapıcı metodu.
        /// Bağımlılık enjeksiyonu ile gerekli servisleri alır.
        /// </summary>
        /// <param name="logger">Loglama servisi</param>
        /// <param name="context">Veritabanı bağlamı</param>
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        /// <summary>
        /// Ana sayfa action metodu.
        /// Yaklaşan etkinlikleri listeler ve öne çıkan etkinlikleri gösterir.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                // Yaklaşan etkinlikleri getir
                var upcomingEvents = await _context.Events
                    .Include(e => e.EventTickets)
                    .Where(e => e.Date > DateTime.Now && e.IsActive)
                    .OrderBy(e => e.Date)
                    .Take(6)
                    .ToListAsync();

                _logger.LogInformation($"Ana sayfa için {upcomingEvents.Count} etkinlik yüklendi.");
                return View(upcomingEvents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ana sayfa yüklenirken hata oluştu.");
                return View(new List<Events>());
            }
        }

        /// <summary>
        /// Hakkımızda sayfası action metodu.
        /// Şirket bilgileri ve misyon/vizyon bilgilerini gösterir.
        /// </summary>
        public IActionResult About()
        {
            return View();
        }

        /// <summary>
        /// İletişim sayfası action metodu.
        /// İletişim formu ve iletişim bilgilerini gösterir.
        /// </summary>
        public IActionResult Contact()
        {
            return View();
        }

        /// <summary>
        /// Gizlilik politikası sayfası action metodu.
        /// KVKK ve gizlilik bilgilerini gösterir.
        /// </summary>
        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Hata sayfası action metodu.
        /// Uygulama genelinde oluşan hataları gösterir.
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>
        /// Etkinlik arama action metodu.
        /// Kullanıcının girdiği kriterlere göre etkinlik araması yapar.
        /// </summary>
        /// <param name="searchTerm">Arama terimi</param>
        /// <param name="category">Kategori filtresi</param>
        /// <param name="city">Şehir filtresi</param>
        [HttpGet]
        public async Task<IActionResult> Search(string searchTerm, string category, string city)
        {
            try
            {
                // Temel sorguyu oluştur
                var query = _context.Events
                    .Include(e => e.EventTickets)
                    .Where(e => e.Date > DateTime.Now && e.IsActive);

                // Arama kriterlerini uygula
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(e => e.Name.Contains(searchTerm) || 
                                           e.Description.Contains(searchTerm));
                }

                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(e => e.Category == category);
                }

                if (!string.IsNullOrEmpty(city))
                {
                    query = query.Where(e => e.Location.Contains(city));
                }

                // Sonuçları getir
                var events = await query.OrderBy(e => e.Date).ToListAsync();

                _logger.LogInformation($"Arama sonucunda {events.Count} etkinlik bulundu.");
                return View("SearchResults", events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlik araması sırasında hata oluştu.");
                return View("SearchResults", new List<Events>());
            }
        }
    }
}
