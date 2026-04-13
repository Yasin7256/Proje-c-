using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBiletSatisSitesi.Services
{
    public class DataImportService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DataImportService> _logger;

        public DataImportService(ApplicationDbContext context, ILogger<DataImportService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task ImportEventsFromCsv(string csvFilePath)
        {
            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    Delimiter = ";",
                    HeaderValidated = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower()
                };

                using var reader = new StreamReader(csvFilePath);
                using var csv = new CsvReader(reader, config);

                csv.Context.RegisterClassMap<EventsMap>();

                var records = csv.GetRecords<Events>().ToList();

                foreach (var record in records)
                {
                    try
                    {
                        record.Id = 0;
                        record.ImageUrl = "/images/events/placeholder.svg";
                        record.IsActive = true;
                        record.SeatMap = "{}";

                        if (record.Date == default)
                        {
                            record.Date = DateTime.Now.AddDays(30);
                        }

                        if (record.StartTime == default)
                        {
                            record.StartTime = new TimeSpan(19, 0, 0);
                        }

                        _context.Events.Add(record);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Etkinlik eklenirken hata oluştu: {record.Name}");
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"{records.Count} etkinlik başarıyla içe aktarıldı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlikler içe aktarılırken hata oluştu.");
                throw;
            }
        }

        public async Task ImportEventTicketsFromCsv(string csvFilePath)
        {
            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    Delimiter = ";",
                    HeaderValidated = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower()
                };

                using var reader = new StreamReader(csvFilePath);
                using var csv = new CsvReader(reader, config);

                csv.Context.RegisterClassMap<EventTicketsMap>();

                var records = csv.GetRecords<EventTickets>().ToList();

                foreach (var record in records)
                {
                    try
                    {
                        record.Id = 0;
                        record.SoldTicketsCount = 0;
                        record.IsOnSale = true;

                        if (record.SaleStartDate == default)
                        {
                            record.SaleStartDate = DateTime.Now;
                        }

                        if (record.SaleEndDate == default)
                        {
                            record.SaleEndDate = DateTime.Now.AddDays(30);
                        }

                        _context.EventTickets.Add(record);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Bilet eklenirken hata oluştu: EventId={record.EventId}, TicketType={record.TicketType}");
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"{records.Count} bilet başarıyla içe aktarıldı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Biletler içe aktarılırken hata oluştu.");
                throw;
            }
        }

        public async Task ImportSoldTicketsFromCsv(string csvFilePath)
        {
            try
            {
                _logger.LogInformation($"CSV dosyası okunuyor: {csvFilePath}");
                
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    Delimiter = ";",
                    HeaderValidated = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower()
                };

                using var reader = new StreamReader(csvFilePath);
                using var csv = new CsvReader(reader, config);

                csv.Context.RegisterClassMap<SoldTicketsMap>();

                var records = csv.GetRecords<SoldTickets>().ToList();
                _logger.LogInformation($"CSV'den {records.Count} kayıt okundu.");

                var importedCount = 0;
                var skippedCount = 0;

                foreach (var record in records)
                {
                    try
                    {
                        _logger.LogInformation($"Kayıt işleniyor: EventId={record.EventId}, AttendeeId={record.AttendeeId}");

                        // Validate required fields
                        if (record.EventId == 0 || record.EventTicketId == 0 || record.AttendeeId == 0)
                        {
                            _logger.LogWarning($"Gerekli alanlar eksik. EventId={record.EventId}, EventTicketId={record.EventTicketId}, AttendeeId={record.AttendeeId}");
                            skippedCount++;
                            continue;
                        }

                        // Check if record already exists
                        var existingTicket = await _context.SoldTickets
                            .FirstOrDefaultAsync(st => 
                                st.EventId == record.EventId &&
                                st.EventTicketId == record.EventTicketId &&
                                st.AttendeeId == record.AttendeeId &&
                                st.FirstName == record.FirstName &&
                                st.LastName == record.LastName &&
                                st.Email == record.Email);

                        if (existingTicket != null)
                        {
                            _logger.LogWarning($"Bilet zaten mevcut. EventId={record.EventId}, AttendeeId={record.AttendeeId}");
                            skippedCount++;
                            continue;
                        }

                        // Validate foreign keys
                        var eventExists = await _context.Events.AnyAsync(e => e.Id == record.EventId);
                        var eventTicketExists = await _context.EventTickets.AnyAsync(et => et.Id == record.EventTicketId);
                        var attendeeExists = await _context.Attendees.AnyAsync(a => a.Id == record.AttendeeId);

                        if (!eventExists)
                        {
                            _logger.LogWarning($"Event with ID {record.EventId} does not exist. Skipping record.");
                            skippedCount++;
                            continue;
                        }

                        if (!eventTicketExists)
                        {
                            _logger.LogWarning($"EventTicket with ID {record.EventTicketId} does not exist. Skipping record.");
                            skippedCount++;
                            continue;
                        }

                        if (!attendeeExists)
                        {
                            _logger.LogWarning($"Attendee with ID {record.AttendeeId} does not exist. Skipping record.");
                            skippedCount++;
                            continue;
                        }

                        // Set default values
                        record.Id = 0;
                        record.IsUsed = false;
                        record.IsCancelled = false;
                        record.QRCode = Guid.NewGuid().ToString();
                        
                        // Set purchase date if not provided
                        if (record.PurchaseDate == default)
                        {
                            record.PurchaseDate = DateTime.Now;
                        }

                        _context.SoldTickets.Add(record);
                        importedCount++;
                        _logger.LogInformation($"Kayıt başarıyla eklendi: EventId={record.EventId}, AttendeeId={record.AttendeeId}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Satılan bilet eklenirken hata oluştu: EventId={record.EventId}, AttendeeId={record.AttendeeId}");
                        skippedCount++;
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"{importedCount} satılan bilet başarıyla içe aktarıldı. {skippedCount} kayıt atlandı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Satılan biletler içe aktarılırken hata oluştu.");
                throw;
            }
        }

        public async Task ImportEventDataFromCsv(string csvFilePath)
        {
            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    Delimiter = ";",
                    HeaderValidated = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower()
                };

                using var reader = new StreamReader(csvFilePath);
                using var csv = new CsvReader(reader, config);

                csv.Context.RegisterClassMap<EventDataMap>();

                var records = csv.GetRecords<Event_data>().ToList();

                foreach (var record in records)
                {
                    try
                    {
                        record.Id = 0;
                        _context.Event_data.Add(record);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Etkinlik verisi eklenirken hata oluştu: EventId={record.EventId}");
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"{records.Count} etkinlik verisi başarıyla içe aktarıldı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Etkinlik verileri içe aktarılırken hata oluştu.");
                throw;
            }
        }

        public async Task ImportAttendeesFromCsv(string csvFilePath)
        {
            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                    Delimiter = ";",
                    HeaderValidated = null,
                    PrepareHeaderForMatch = args => args.Header.ToLower()
                };

                using var reader = new StreamReader(csvFilePath);
                using var csv = new CsvReader(reader, config);

                csv.Context.RegisterClassMap<AttendeesMap>();

                var records = csv.GetRecords<Attendees>().ToList();

                foreach (var record in records)
                {
                    try
                    {
                        record.Id = 0;
                        _context.Attendees.Add(record);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Katılımcı eklenirken hata oluştu: {record.Email}");
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation($"{records.Count} katılımcı başarıyla içe aktarıldı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Katılımcılar içe aktarılırken hata oluştu.");
                throw;
            }
        }
    }

    public sealed class EventsMap : ClassMap<Events>
    {
        public EventsMap()
        {
            Map(m => m.Id).Ignore();
            Map(m => m.Name).Name("name");
            Map(m => m.Description).Name("description");
            Map(m => m.Date).Name("date");
            Map(m => m.Location).Name("location");
            Map(m => m.ImageUrl).Name("imageurl");
            Map(m => m.Category).Name("category");
            Map(m => m.Organizer).Name("organizer");
            Map(m => m.MaxAttendees).Name("maxattendees");
            Map(m => m.StartTime).Name("starttime");
            Map(m => m.Duration).Name("duration");
            Map(m => m.SeatMap).Name("seatmap");
            Map(m => m.AgeRestriction).Name("agerestriction");
            Map(m => m.AdditionalInfo).Name("additionalinfo");
            Map(m => m.IsActive).Name("isactive");
        }
    }

    public sealed class EventTicketsMap : ClassMap<EventTickets>
    {
        public EventTicketsMap()
        {
            Map(m => m.Id).Ignore();
            Map(m => m.EventId).Name("eventid");
            Map(m => m.TicketType).Name("tickettype");
            Map(m => m.Price).Name("price");
            Map(m => m.TotalTickets).Name("totaltickets");
            Map(m => m.SoldTicketsCount).Name("soldticketscount");
            Map(m => m.Description).Name("description");
            Map(m => m.Perks).Name("perks");
            Map(m => m.IsOnSale).Name("isonsale");
            Map(m => m.SaleStartDate).Name("salestartdate");
            Map(m => m.SaleEndDate).Name("saleenddate");
        }
    }

    public sealed class SoldTicketsMap : ClassMap<SoldTickets>
    {
        public SoldTicketsMap()
        {
            Map(m => m.Id).Ignore();
            Map(m => m.EventId).Name("EventId");
            Map(m => m.EventTicketId).Name("EventTicketId");
            Map(m => m.AttendeeId).Name("AttendeeId");
            Map(m => m.FirstName).Name("FirstName");
            Map(m => m.LastName).Name("LastName");
            Map(m => m.Email).Name("Email");
            Map(m => m.Phone).Name("Phone");
            Map(m => m.PurchaseDate).Name("PurchaseDate");
            Map(m => m.PaidAmount).Name("PaidAmount");
            Map(m => m.QRCode).Ignore();
            Map(m => m.SeatNumber).Name("SeatNumber");
            Map(m => m.IsUsed).Name("IsUsed");
            Map(m => m.UsedDate).Name("UsedDate");
            Map(m => m.IsCancelled).Name("IsCancelled");
            Map(m => m.CancellationDate).Name("CancellationDate").TypeConverterOption.NullValues("NULL", "null", "");
            Map(m => m.CancellationReason).Name("CancellationReason");
        }
    }

    public sealed class EventDataMap : ClassMap<Event_data>
    {
        public EventDataMap()
        {
            Map(m => m.Id).Ignore();
            Map(m => m.EventId).Name("eventid");
            Map(m => m.Description).Name("description");
            Map(m => m.Category).Name("category");
            Map(m => m.MaxAttendees).Name("maxattendees");
            Map(m => m.Organizer).Name("organizer");
        }
    }

    public sealed class AttendeesMap : ClassMap<Attendees>
    {
        public AttendeesMap()
        {
            Map(m => m.Id).Ignore();
            Map(m => m.FirstName).Name("firstname");
            Map(m => m.LastName).Name("lastname");
            Map(m => m.Email).Name("email");
            Map(m => m.Phone).Name("phone");
        }
    }
} 