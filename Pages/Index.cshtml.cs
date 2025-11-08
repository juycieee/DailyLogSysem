using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DailyLogSystem.Models;
using DailyLogSystem.Services;
using System.Threading.Tasks;

namespace DailyLogSystem.Pages
{
    public class IndexModel : PageModel
    {
        private readonly MongoDbService _mongoService;
        private readonly EmailService _emailService;

        [BindProperty]
        public Employee Input { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public IndexModel(MongoDbService mongoService, EmailService emailService)
        {
            _mongoService = mongoService;
            _emailService = emailService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Trim & lowercase email for consistent search
            var emailInput = Input.Email.Trim().ToLower();
            var passwordInput = Input.Password.Trim();

            // Find employee case-insensitive
            var employee = await _mongoService.GetByEmailAsync(emailInput);

            if (employee == null || employee.Password.Trim() != passwordInput)
            {
                ErrorMessage = "Invalid email or password.";
                return Page();
            }

            // Send login notification
            var subject = "Login Notification - Daily Log System";
            var body = $@"
        <h3>Hi {employee.FullName},</h3>
        <p>You have successfully logged in to the Daily Log System.</p>
        <p><a href='https://localhost:7102/Dashboard'>Click here to Dashboard</a></p>
        <p>– Daily Log System Team</p>";
            _emailService.SendEmail(employee.Email, subject, body);

            TempData["SuccessMessage"] = "Login successful! Please check your email for the dashboard link.";
            return RedirectToPage("Index");
        }
    }
}
