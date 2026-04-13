using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;
using Microsoft.EntityFrameworkCore;
using EtkinlikBiletSatisSitesi.Models.ViewModels;
using System.Threading.Tasks;
using System.Linq;
using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace EtkinlikBiletSatisSitesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> InitializeAdmin()
        {
            try
            {
                // Admin rolünü kontrol et ve oluştur
                var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
                if (adminRole == null)
                {
                    adminRole = new IdentityRole("Admin");
                    var roleResult = await _context.Roles.AddAsync(adminRole);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Admin rolü oluşturuldu.";
                }

                // Admin kullanıcısını kontrol et
                var adminUser = await _userManager.FindByNameAsync("admin");
                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = "admin",
                        Email = "admin@example.com",
                        EmailConfirmed = true,
                        PhoneNumber = "5555555555",
                        PhoneNumberConfirmed = true,
                        FirstName = "Admin",
                        LastName = "User"
                    };

                    var createResult = await _userManager.CreateAsync(adminUser, "Admin123!");
                    if (!createResult.Succeeded)
                    {
                        var errors = string.Join(", ", createResult.Errors.Select(e => e.Description));
                        TempData["Error"] = $"Admin kullanıcısı oluşturulamadı: {errors}";
                        return RedirectToAction("Index", "Home");
                    }

                    // Role ekle
                    var addToRoleResult = await _userManager.AddToRoleAsync(adminUser, "Admin");
                    if (!addToRoleResult.Succeeded)
                    {
                        var errors = string.Join(", ", addToRoleResult.Errors.Select(e => e.Description));
                        TempData["Error"] = $"Admin rolü atanamadı: {errors}";
                        return RedirectToAction("Index", "Home");
                    }

                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Admin kullanıcısı başarıyla oluşturuldu ve role eklendi.";
                }
                else
                {
                    // Kullanıcı var ama role ekli mi kontrol et
                    var isInRole = await _userManager.IsInRoleAsync(adminUser, "Admin");
                    if (!isInRole)
                    {
                        var addToRoleResult = await _userManager.AddToRoleAsync(adminUser, "Admin");
                        if (!addToRoleResult.Succeeded)
                        {
                            var errors = string.Join(", ", addToRoleResult.Errors.Select(e => e.Description));
                            TempData["Error"] = $"Admin rolü atanamadı: {errors}";
                            return RedirectToAction("Index", "Home");
                        }
                        await _context.SaveChangesAsync();
                        TempData["Message"] = "Mevcut admin kullanıcısına Admin rolü eklendi.";
                    }
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Bir hata oluştu: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var totalRevenue = (await _context.SoldTickets.Select(st => st.PaidAmount).ToListAsync()).Sum();
                var viewModel = new AdminDashboardViewModel
                {
                    TotalEvents = await _context.Events.CountAsync(),
                    TotalTickets = await _context.EventTickets.CountAsync(),
                    TotalAttendees = await _context.Attendees.CountAsync(),
                    TotalSoldTickets = await _context.SoldTickets.CountAsync(),
                    TotalRevenue = totalRevenue,
                    RecentEvents = await _context.Events.OrderByDescending(e => e.Date).Take(5).ToListAsync(),
                    RecentAttendees = await _context.Attendees.OrderByDescending(a => a.Id).Take(5).ToListAsync()
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.ToString();
                return View("Error");
            }
        }

        public async Task<IActionResult> EventManagement()
        {
            try
            {
                var events = await _context.Events.Include(e => e.EventTickets).OrderByDescending(e => e.Date).ToListAsync();
                return View(events);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.ToString();
                return View("Error");
            }
        }

        public async Task<IActionResult> UserManagement()
        {
            try
            {
                var attendees = await _context.Attendees
                    .Include(a => a.SoldTickets)
                    .ToListAsync();
                return View(attendees);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.ToString();
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUserDetails(int id)
        {
            try
            {
                var attendee = await _context.Attendees
                    .Include(a => a.SoldTickets)
                    .ThenInclude(st => st.EventTicket)
                    .ThenInclude(et => et.Event)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (attendee == null)
                {
                    return NotFound();
                }

                return PartialView("_UserDetails", attendee);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var attendee = await _context.Attendees
                    .Include(a => a.SoldTickets)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (attendee == null)
                {
                    return Json(new { success = false, message = "Kullanıcı bulunamadı." });
                }

                // Kullanıcının biletlerini kontrol et
                if (attendee.SoldTickets != null && attendee.SoldTickets.Any())
                {
                    return Json(new { success = false, message = "Bu kullanıcının aktif biletleri var. Önce biletleri iptal edilmelidir." });
                }

                _context.Attendees.Remove(attendee);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> TicketManagement()
        {
            try
            {
                var tickets = await _context.SoldTickets
                    .Include(t => t.EventTicket)
                    .ThenInclude(et => et.Event)
                    .Include(t => t.Attendee)
                    .OrderByDescending(t => t.PurchaseDate)
                    .ToListAsync();
                return View(tickets);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.ToString();
                return View("Error");
            }
        }

        public async Task<IActionResult> Reports()
        {
            try
            {
                var events = await _context.Events
                    .Include(e => e.EventTickets)
                        .ThenInclude(et => et.SoldTickets)
                    .ToListAsync();

                var eventStats = events.Select(e => new EventStatistics
                {
                    EventName = e.Name,
                    TotalTicketsSold = e.EventTickets.SelectMany(et => et.SoldTickets).Count(),
                    Revenue = e.EventTickets.SelectMany(et => et.SoldTickets).Sum(t => t.PaidAmount)
                }).ToList();

                var viewModel = new AdminReportsViewModel
                {
                    EventStats = eventStats,
                    TotalRevenue = eventStats.Sum(es => es.Revenue),
                    TotalTicketsSold = eventStats.Sum(es => es.TotalTicketsSold),
                    MostPopularEvent = eventStats.OrderByDescending(es => es.TotalTicketsSold).FirstOrDefault()?.EventName ?? "-",
                    HighestRevenueEvent = eventStats.OrderByDescending(es => es.Revenue).FirstOrDefault()?.EventName ?? "-"
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.ToString();
                return View("Error");
            }
        }
    }
} 