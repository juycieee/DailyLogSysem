using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DailyLogSystem.Models;
using DailyLogSystem.Services;

namespace DailyLogSystem.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly MongoDbService _mongoService;
        private readonly EmailService _emailService;

        [BindProperty]
        public Employee Input { get; set; } = new();

        public RegisterModel(MongoDbService mongoService, EmailService emailService)
        {
            _mongoService = mongoService;
            _emailService = emailService;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // 🔹 Normalize input
            Input.Email = Input.Email.Trim().ToLower();
            Input.Password = Input.Password.Trim();
            Input.FullName = Input.FullName.Trim();

            // 🔹 Save to MongoDB
            await _mongoService.CreateEmployeeAsync(Input);

            // 🔹 Send confirmation email
            var subject = "Registration Successful - Daily Log System";
            var body = $@"
        <h3>Hi {Input.FullName},</h3>
        <p>Thank you for registering to the Daily Log System.</p>
        <p>You can now access your account using the link below:</p>
        <p><a href='https://localhost:7102/Dashboard'>Click here to Dashboard</a></p>
        <br/>
        <p>– Daily Log System Team</p>";

            _emailService.SendEmail(Input.Email, subject, body);

            return RedirectToPage("RegisterSuccess");
        }
    }
}
