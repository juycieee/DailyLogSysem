using Microsoft.AspNetCore.Mvc.RazorPages;
using DailyLogSystem.Models;

namespace DailyLogSystem.Pages
{
    public class DashboardModel : PageModel
    {
        public string EmployeeId { get; set; } = "123";
        public string EmployeeName { get; set; } = "John Doe";
        public TodayRecord? TodayRecord { get; set; } // adjust according to your model

        public void OnGet()
        {
            // populate properties
        }

        public void OnPostTimeIn()
        {
            // handle time in
        }

        public void OnPostTimeOut()
        {
            // handle time out
        }
    }
}
