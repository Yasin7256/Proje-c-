using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;
using Microsoft.AspNetCore.Authorization;
using EtkinlikBiletSatisSitesi.Services;

namespace EtkinlikBiletSatisSitesi.Controllers
{
    /// <summary>
    /// Etkinlik işlemlerini yöneten controller sınıfı.
    /// Etkinlik listeleme, oluşturma, düzenleme ve silme işlemlerini yönetir.
    /// </summary>
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EventsController> _logger;

        /// <summary>
        /// Controller yapıcı metodu.
        /// Bağımlılık enjeksiyonu ile gerekli servisleri alır.
        /// </summary>
        public EventsController(
            ApplicationDbContext context,
            ILogger<EventsController> logger
        )
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Etkinlik listesi sayfası.
        /// Tüm etkinlikleri listeler ve filtreleme imkanı sunar.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                var events = await _context.Events
                    .Include(e => e.EventTickets)
                    .OrderByDescending(e => e.Date)
                    .ToListAsync();

                _logger.LogInformation($"{events.Count} etkinlik listelendi.");
                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlikler listelenirken hata oluştu.");
                return View(new List<Events>());
            }
        }

        /// <summary>
        /// Etkinlik detay sayfası.
        /// Seçilen etkinliğin tüm detaylarını ve bilet seçeneklerini gösterir.
        /// </summary>
        /// <param name="id">Etkinlik ID</param>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                _logger.LogWarning("Geçersiz etkinlik ID'si ile detay sayfası istendi.");
                return NotFound();
            }

            try
            {
                var @event = await _context.Events
                    .Include(e => e.EventTickets)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (@event == null)
                {
                    _logger.LogWarning($"ID={id} olan etkinlik bulunamadı.");
                    return NotFound();
                }

                return View(@event);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID={id} olan etkinlik detayları getirilirken hata oluştu.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Yeni etkinlik oluşturma sayfası.
        /// Sadece admin kullanıcıların erişebileceği bir sayfadır.
        /// </summary>
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Yeni etkinlik oluşturma işlemi.
        /// Form verilerini alır ve yeni etkinlik kaydı oluşturur.
        /// </summary>
        /// <param name="event">Etkinlik modeli</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name,Description,Date,Location,Category,Organizer,MaxAttendees,StartTime,Duration,SeatMap,AgeRestriction,AdditionalInfo")] Events @event)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Etkinlik görseli için varsayılan görsel kullan
                    @event.ImageUrl = "/images/events/placeholder.svg";
                    @event.IsActive = true;

                    _context.Add(@event);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation($"Yeni etkinlik oluşturuldu: {@event.Name}");
                    return RedirectToAction(nameof(Index));
                }

                return View(@event);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlik oluşturulurken hata oluştu.");
                ModelState.AddModelError("", "Etkinlik oluşturulurken bir hata oluştu. Lütfen tekrar deneyin.");
                return View(@event);
            }
        }

        /// <summary>
        /// Etkinlik düzenleme sayfası.
        /// Var olan bir etkinliğin bilgilerini düzenleme imkanı sunar.
        /// </summary>
        /// <param name="id">Etkinlik ID</param>
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var @event = await _context.Events
                    .Include(e => e.EventTickets)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (@event == null)
                {
                    return NotFound();
                }

                return View(@event);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID={id} olan etkinlik düzenleme sayfası açılırken hata oluştu.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Etkinlik düzenleme işlemi.
        /// Form verilerini alır ve etkinlik kaydını günceller.
        /// </summary>
        /// <param name="id">Etkinlik ID</param>
        /// <param name="event">Güncellenmiş etkinlik modeli</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Date,Location,Category,Organizer,MaxAttendees,StartTime,Duration,SeatMap,AgeRestriction,AdditionalInfo,IsActive")] Events @event)
        {
            if (id != @event.Id)
            {
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(@event);
                        await _context.SaveChangesAsync();
                        _logger.LogInformation($"Etkinlik güncellendi: {@event.Name}");
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!EventExists(@event.Id))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    return RedirectToAction(nameof(Index));
                }
                return View(@event);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID={id} olan etkinlik güncellenirken hata oluştu.");
                ModelState.AddModelError("", "Etkinlik güncellenirken bir hata oluştu. Lütfen tekrar deneyin.");
                return View(@event);
            }
        }

        /// <summary>
        /// Etkinlik silme onay sayfası.
        /// Silinecek etkinliğin bilgilerini gösterir ve onay ister.
        /// </summary>
        /// <param name="id">Etkinlik ID</param>
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var @event = await _context.Events
                    .Include(e => e.EventTickets)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (@event == null)
                {
                    return NotFound();
                }

                return View(@event);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID={id} olan etkinlik silme sayfası açılırken hata oluştu.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Etkinlik silme işlemi.
        /// Onay alındıktan sonra etkinliği veritabanından siler.
        /// </summary>
        /// <param name="id">Etkinlik ID</param>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var @event = await _context.Events.FindAsync(id);
                if (@event != null)
                {
                    _context.Events.Remove(@event);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation($"Etkinlik silindi: {@event.Name}");
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID={id} olan etkinlik silinirken hata oluştu.");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Etkinliğin var olup olmadığını kontrol eder.
        /// </summary>
        /// <param name="id">Etkinlik ID</param>
        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.Id == id);
        }
    }
}
