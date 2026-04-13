using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;
using EtkinlikBiletSatisSitesi.Services;
using System;
using System.Threading.Tasks;

namespace EtkinlikBiletSatisSitesi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DataImportController : Controller
    {
        private readonly DataImportService _dataImportService;
        private readonly ILogger<DataImportController> _logger;

        public DataImportController(DataImportService dataImportService, ILogger<DataImportController> logger)
        {
            _dataImportService = dataImportService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportEvents(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return View("Error", new ErrorViewModel { Message = "Lütfen bir dosya seçin." });
            }

            try
            {
                var tempFilePath = Path.GetTempFileName();
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await _dataImportService.ImportEventsFromCsv(tempFilePath);
                System.IO.File.Delete(tempFilePath);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlik verileri içe aktarılırken hata oluştu.");
                return View("Error", new ErrorViewModel { Message = "Etkinlik verileri içe aktarılırken bir hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ImportEventTickets(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return View("Error", new ErrorViewModel { Message = "Lütfen bir dosya seçin." });
            }

            try
            {
                var tempFilePath = Path.GetTempFileName();
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await _dataImportService.ImportEventTicketsFromCsv(tempFilePath);
                System.IO.File.Delete(tempFilePath);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bilet verileri içe aktarılırken hata oluştu.");
                return View("Error", new ErrorViewModel { Message = "Bilet verileri içe aktarılırken bir hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ImportSoldTickets(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return View("Error", new ErrorViewModel { Message = "Lütfen bir dosya seçin." });
            }

            try
            {
                var tempFilePath = Path.GetTempFileName();
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await _dataImportService.ImportSoldTicketsFromCsv(tempFilePath);
                System.IO.File.Delete(tempFilePath);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Satılan bilet verileri içe aktarılırken hata oluştu.");
                return View("Error", new ErrorViewModel { Message = "Satılan bilet verileri içe aktarılırken bir hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ImportEventData(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return View("Error", new ErrorViewModel { Message = "Lütfen bir dosya seçin." });
            }

            try
            {
                var tempFilePath = Path.GetTempFileName();
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await _dataImportService.ImportEventDataFromCsv(tempFilePath);
                System.IO.File.Delete(tempFilePath);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlik verileri içe aktarılırken hata oluştu.");
                return View("Error", new ErrorViewModel { Message = "Etkinlik verileri içe aktarılırken bir hata oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ImportAttendees(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return View("Error", new ErrorViewModel { Message = "Lütfen bir dosya seçin." });
            }

            try
            {
                var tempFilePath = Path.GetTempFileName();
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await _dataImportService.ImportAttendeesFromCsv(tempFilePath);
                System.IO.File.Delete(tempFilePath);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Katılımcı verileri içe aktarılırken hata oluştu.");
                return View("Error", new ErrorViewModel { Message = "Katılımcı verileri içe aktarılırken bir hata oluştu: " + ex.Message });
            }
        }
    }
} 