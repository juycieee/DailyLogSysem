using System;

namespace DailyLogSystem.Models
{
    public class TodayRecord
    {
        public int Id { get; set; }

        public string EmployeeName { get; set; } = string.Empty; // prevents null errors
        public string Status { get; set; } = string.Empty;       // prevents null errors

        public DateTime TimeIn { get; set; }    // Add TimeIn
        public DateTime TimeOut { get; set; }   // Add TimeOut

        // Optional: calculate total hours automatically
        public double TotalHours
        {
            get
            {
                return (TimeOut - TimeIn).TotalHours;
            }
        }
    }
}
