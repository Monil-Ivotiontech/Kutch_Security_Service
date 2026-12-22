using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KutchSecurityService.Pages;

public class ContactModel : PageModel
{
    private static readonly SemaphoreSlim FileLock = new(1, 1);
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<ContactModel> _log;

    public ContactModel(IWebHostEnvironment env, ILogger<ContactModel> log)
    {
        _env = env;
        _log = log;
    }

    [BindProperty] public EnquiryInput Input { get; set; } = new();

    /// <summary>Honeypot field – real visitors never fill this in.</summary>
    [BindProperty] public string? Website { get; set; }

    [TempData] public string? Success { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!string.IsNullOrEmpty(Website))
            return RedirectToPage(); // bot – pretend success silently

        if (!ModelState.IsValid)
            return Page();

        var record = new
        {
            ReceivedUtc = DateTime.UtcNow,
            Input.Name,
            Input.Organisation,
            Input.Email,
            Input.Phone,
            Input.Requirement,
            Input.Message
        };

        // Enquiries are stored locally; wire up e-mail/SMTP here when credentials are available.
        var dir = Path.Combine(_env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dir);
        await FileLock.WaitAsync();
        try
        {
            await System.IO.File.AppendAllTextAsync(Path.Combine(dir, "enquiries.jsonl"),
                JsonSerializer.Serialize(record) + Environment.NewLine);
        }
        finally { FileLock.Release(); }

        _log.LogInformation("New enquiry received from {Name} ({Organisation})", Input.Name, Input.Organisation);
        Success = "Thank you – your enquiry has been received. Our team will contact you shortly.";
        return RedirectToPage();
    }
}

public class EnquiryInput
{
    [Required(ErrorMessage = "Please enter your name."), StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(150)]
    public string? Organisation { get; set; }

    [Required(ErrorMessage = "Please enter your email."), EmailAddress(ErrorMessage = "Enter a valid email address."), StringLength(150)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please enter a phone number."), Phone(ErrorMessage = "Enter a valid phone number."), StringLength(20)]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Please choose a requirement.")]
    public string Requirement { get; set; } = "";

    [Required(ErrorMessage = "Please tell us a little about your requirement."), StringLength(2000)]
    public string Message { get; set; } = "";
}
