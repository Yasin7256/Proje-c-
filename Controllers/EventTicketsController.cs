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
using Microsoft.Extensions.Logging;

namespace EtkinlikBiletSatisSitesi.Controllers
{
    [Authorize]
    public class EventTicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EventTicketsController> _logger;

        public EventTicketsController(ApplicationDbContext context, ILogger<EventTicketsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: EventTickets
        public async Task<IActionResult> Index()
        {
            var tickets = await _context.EventTickets
                .Include(e => e.Event)
                .OrderBy(e => e.Event.Date)
                .ToListAsync();
            return View(tickets);
        }

        // GET: EventTickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventTicket = await _context.EventTickets
                .Include(e => e.Event)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (eventTicket == null)
            {
                return NotFound();
            }

            return View(eventTicket);
        }

        // GET: EventTickets/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create(int? eventId)
        {
            ViewData["EventId"] = new SelectList(_context.Events.OrderBy(e => e.Name), "Id", "Name", eventId);
            
            if (eventId.HasValue)
            {
                var eventTicket = new EventTickets { EventId = eventId.Value, IsOnSale = true };
                return View(eventTicket);
            }
            
            return View();
        }

        // POST: EventTickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,EventId,TicketType,Price,TotalTickets,Description,Perks,IsOnSale,SaleStartDate,SaleEndDate")] EventTickets eventTicket)
        {
            if (ModelState.IsValid)
            {
                _context.Add(eventTicket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(eventTicket);
        }

        // GET: EventTickets/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventTicket = await _context.EventTickets.FindAsync(id);
            if (eventTicket == null)
            {
                return NotFound();
            }
            return View(eventTicket);
        }

        // POST: EventTickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EventId,TicketType,Price,TotalTickets,Description,Perks,IsOnSale,SaleStartDate,SaleEndDate")] EventTickets eventTicket)
        {
            if (id != eventTicket.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(eventTicket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventTicketExists(eventTicket.Id))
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
            return View(eventTicket);
        }

        // GET: EventTickets/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var eventTicket = await _context.EventTickets
                .Include(e => e.Event)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (eventTicket == null)
            {
                return NotFound();
            }

            return View(eventTicket);
        }

        // POST: EventTickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventTicket = await _context.EventTickets
                .Include(e => e.SoldTickets)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (eventTicket == null)
            {
                return NotFound();
            }

            if (eventTicket.SoldTickets.Any())
            {
                TempData["ErrorMessage"] = "Bu bilet türüne ait satılmış biletler olduğu için silinemez.";
                return RedirectToAction(nameof(Index));
            }

            _context.EventTickets.Remove(eventTicket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Bilet türü başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }

        private bool EventTicketExists(int id)
        {
            return _context.EventTickets.Any(e => e.Id == id);
        }
    }
}
