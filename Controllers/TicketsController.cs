using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;
using EtkinlikBiletSatisSitesi.Models.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace EtkinlikBiletSatisSitesi.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TicketsController> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketsController(ApplicationDbContext context, ILogger<TicketsController> logger, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }

        // GET: Tickets
        public async Task<IActionResult> Index()
        {
            return View(await _context.SoldTickets
                .Include(t => t.EventTicket)
                .ThenInclude(et => et.Event)
                .ToListAsync());
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.SoldTickets
                .Include(t => t.EventTicket)
                .ThenInclude(et => et.Event)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        // GET: Tickets/Create
        public async Task<IActionResult> Create()
        {
            var availableEventTickets = await _context.EventTickets
                .Include(et => et.Event)
                .Where(et => et.Event.Date > DateTime.Now)
                .ToListAsync();

            ViewData["EventTicketId"] = new SelectList(availableEventTickets, "Id", "TicketType");
            ViewData["AttendeeId"] = new SelectList(_context.Attendees, "Id", "Email");
            return View();
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventId,EventTicketId,FirstName,LastName,Email,Phone")] SoldTickets soldTickets)
        {
            if (ModelState.IsValid)
            {
                // Katılımcı oluştur veya mevcut katılımcıyı bul
                var attendee = await _context.Attendees
                    .FirstOrDefaultAsync(a => a.Email == soldTickets.Email);

                if (attendee == null)
                {
                    attendee = new Attendees
                    {
                        FirstName = soldTickets.FirstName,
                        LastName = soldTickets.LastName,
                        Email = soldTickets.Email,
                        Phone = soldTickets.Phone
                    };
                    _context.Attendees.Add(attendee);
                    await _context.SaveChangesAsync();
                }

                soldTickets.AttendeeId = attendee.Id;
                soldTickets.PurchaseDate = DateTime.Now;
                soldTickets.QRCode = Guid.NewGuid().ToString();

                _context.Add(soldTickets);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AttendeeId"] = new SelectList(_context.Attendees, "Id", "Email", soldTickets.AttendeeId);
            ViewData["EventTicketId"] = new SelectList(_context.EventTickets, "Id", "TicketType", soldTickets.EventTicketId);
            return View(soldTickets);
        }

        // GET: Tickets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.SoldTickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            ViewData["AttendeeId"] = new SelectList(_context.Attendees, "Id", "Email", ticket.AttendeeId);
            ViewData["EventTicketId"] = new SelectList(_context.EventTickets, "Id", "TicketType", ticket.EventTicketId);
            return View(ticket);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AttendeeId,EventTicketId,PurchaseDate")] SoldTickets ticket)
        {
            if (id != ticket.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketExists(ticket.Id))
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
            ViewData["AttendeeId"] = new SelectList(_context.Attendees, "Id", "Email", ticket.AttendeeId);
            ViewData["EventTicketId"] = new SelectList(_context.EventTickets, "Id", "TicketType", ticket.EventTicketId);
            return View(ticket);
        }

        [Authorize]
        public async Task<IActionResult> MyTickets()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();
            var tickets = await _context.SoldTickets
                .Include(t => t.EventTicket)
                .ThenInclude(et => et.Event)
                .Where(t => t.ApplicationUserId == user.Id)
                .OrderByDescending(t => t.PurchaseDate)
                .ToListAsync();
            return View(tickets);
        }

        [Authorize]
        public async Task<IActionResult> Buy(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventTicket = await _context.EventTickets
                .Include(et => et.Event)
                .FirstOrDefaultAsync(et => et.Id == id);

            if (eventTicket == null)
            {
                return NotFound();
            }

            if (!eventTicket.IsOnSale || eventTicket.AvailableTickets <= 0)
            {
                TempData["ErrorMessage"] = "Bu bilet türü şu anda satışta değil veya tükenmiş.";
                return RedirectToAction("Details", "Events", new { id = eventTicket.EventId });
            }

            var viewModel = new BuyTicketViewModel
            {
                EventTicketId = eventTicket.Id,
                TicketType = eventTicket.TicketType,
                Price = eventTicket.Price,
                EventName = eventTicket.Event?.Name ?? "Etkinlik Adı Yok",
                EventStartDate = eventTicket.Event?.Date ?? DateTime.MinValue,
                EventLocation = eventTicket.Event?.Location ?? "Konum Yok"
            };

            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy(BuyTicketViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Challenge();

                var eventTicket = await _context.EventTickets
                    .Include(et => et.Event)
                    .FirstOrDefaultAsync(et => et.Id == model.EventTicketId);

                if (eventTicket == null)
                {
                    return NotFound();
                }

                if (!eventTicket.IsOnSale || eventTicket.AvailableTickets <= 0)
                {
                    ModelState.AddModelError("", "Bu bilet türü artık satışta değil veya tükenmiş.");
                    return View(model);
                }

                // Validate payment method specific fields
                if (model.PaymentMethod == "creditCard")
                {
                    if (string.IsNullOrEmpty(model.CardHolderName) ||
                        string.IsNullOrEmpty(model.CardNumber) ||
                        !model.ExpiryMonth.HasValue ||
                        !model.ExpiryYear.HasValue ||
                        string.IsNullOrEmpty(model.CVV))
                    {
                        ModelState.AddModelError("", "Lütfen tüm kredi kartı bilgilerini doldurunuz.");
                        return View(model);
                    }
                }
                else if (model.PaymentMethod == "cashOnDelivery")
                {
                    if (string.IsNullOrEmpty(model.DeliveryAddress))
                    {
                        ModelState.AddModelError("", "Lütfen teslimat adresini doldurunuz.");
                        return View(model);
                    }
                }

                if (string.IsNullOrEmpty(model.Phone))
                {
                    ModelState.AddModelError("", "Lütfen telefon numaranızı giriniz.");
                    return View(model);
                }

                var ticket = new SoldTickets
                {
                    EventId = eventTicket.EventId,
                    EventTicketId = eventTicket.Id,
                    FirstName = user.FirstName ?? string.Empty,
                    LastName = user.LastName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    Phone = model.Phone ?? user.PhoneNumber ?? string.Empty,
                    PurchaseDate = DateTime.Now,
                    PaidAmount = eventTicket.Price,
                    QRCode = Guid.NewGuid().ToString(),
                    ApplicationUserId = user.Id,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = model.PaymentMethod == "creditCard" ? "Paid" : "Pending"
                };

                // Kullanıcıyı Attendee olarak ekle veya güncelle
                var attendee = await _context.Attendees
                    .FirstOrDefaultAsync(a => a.Email == user.Email);

                if (attendee == null)
                {
                    attendee = new Attendees
                    {
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email,
                        Phone = model.Phone ?? user.PhoneNumber
                    };
                    _context.Attendees.Add(attendee);
                }
                else
                {
                    // Mevcut kullanıcının telefon numarasını güncelle
                    attendee.Phone = model.Phone ?? user.PhoneNumber ?? attendee.Phone;
                }
                await _context.SaveChangesAsync();

                ticket.AttendeeId = attendee.Id;
                _context.SoldTickets.Add(ticket);
                eventTicket.SoldTicketsCount++;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = model.PaymentMethod == "creditCard" 
                    ? "Biletiniz başarıyla satın alındı!" 
                    : "Siparişiniz alındı. Kapıda ödeme ile biletinizi teslim alabilirsiniz.";

                return RedirectToAction("MyTickets");
            }

            // If we got this far, something failed, redisplay form
            var refreshedEventTicket = await _context.EventTickets
                .Include(et => et.Event)
                .FirstOrDefaultAsync(et => et.Id == model.EventTicketId);

            if (refreshedEventTicket != null)
            {
                model.EventName = refreshedEventTicket.Event?.Name ?? "Etkinlik Adı Yok";
                model.EventStartDate = refreshedEventTicket.Event?.Date ?? DateTime.MinValue;
                model.EventLocation = refreshedEventTicket.Event?.Location ?? "Konum Yok";
            }

            return View(model);
        }

        // GET: Tickets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.SoldTickets
                .Include(t => t.Attendee)
                .Include(t => t.EventTicket)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticket = await _context.SoldTickets.FindAsync(id);
            if (ticket != null)
            {
                _context.SoldTickets.Remove(ticket);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TicketExists(int id)
        {
            return _context.SoldTickets.Any(e => e.Id == id);
        }
    }
}
