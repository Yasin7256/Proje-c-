using System.Collections.Generic;
using EtkinlikBiletSatisSitesi.veritabani_dosyalari.Models;

namespace EtkinlikBiletSatisSitesi.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int TotalTickets { get; set; }
        public int TotalAttendees { get; set; }
        public int TotalSoldTickets { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Events> RecentEvents { get; set; } = new List<Events>();
        public List<Attendees> RecentAttendees { get; set; } = new List<Attendees>();
    }
} 