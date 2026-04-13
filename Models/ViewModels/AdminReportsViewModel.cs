using System;
using System.Collections.Generic;

namespace EtkinlikBiletSatisSitesi.Models.ViewModels
{
    public class AdminReportsViewModel
    {
        public List<EventStatistics> EventStats { get; set; } = new List<EventStatistics>();
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public string? MostPopularEvent { get; set; }
        public string? HighestRevenueEvent { get; set; }
        public int TotalEvents { get; set; }
        public string? EventName { get; set; }
        public DateTime ReportDate { get; set; }
    }

    public class EventStatistics
    {
        public string EventName { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal Revenue { get; set; }
    }
} 