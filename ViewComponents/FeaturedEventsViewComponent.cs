using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;

namespace EtkinlikBiletSatisSitesi.ViewComponents
{
    public class FeaturedEventsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public FeaturedEventsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var featuredEvents = await _context.Events
                .Include(e => e.EventTickets)
                .Where(e => e.Date > DateTime.Now)
                .OrderBy(e => e.Date)
                .Take(6)
                .ToListAsync();

            return View(featuredEvents);
        }
    }
} 