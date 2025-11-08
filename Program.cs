using DailyLogSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// MongoDB config
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.AddSingleton<MongoDbService>();

builder.Services.AddRazorPages();
// Email service
builder.Services.AddSingleton<EmailService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

// ? Redirect root "/" to Index/Login page
app.MapGet("/", () => Results.Redirect("/Index"));

app.MapRazorPages();

app.Run();
