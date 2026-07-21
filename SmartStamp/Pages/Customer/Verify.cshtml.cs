using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SmartStamp.Pages.Data;
using SmartStamp.Services;
using SmartStamp.Constants;


public class VerifyModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly EmailService _emailService;

    public VerifyModel(AppDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [BindProperty]
    public string? Email { get; set; }

    [BindProperty]
    public string? Otp { get; set; }

    public string? Error { get; set; }

    public bool IsOtpSent { get; set; }

    public IActionResult OnGet()
    {
        IsOtpSent = HttpContext.Session.GetString("OTP") != null;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string action)
    {
        if (action == "send")
        {
            // 🔍 check email exists
            var exists = await _context.Users
            .AnyAsync(x => x.Email == Email);

        if (!exists)
        {
            // check in Orders table also
            exists = await _context.Orders
                .AnyAsync(x => x.Email == Email);
        }

            if (!exists)
            {
                Error = " Email not registered!";
                return Page();
            }

            //  Generate OTP
            var otp = new Random().Next(100000, 999999).ToString();

            // Save in session
            HttpContext.Session.SetString("OTP", otp);
            HttpContext.Session.SetString("OTPEmail", Email);

            IsOtpSent = true;

            
            await _emailService.SendEmail(
            Email,
            "Your OTP Code ",
            $"Your OTP is: <b>{otp}</b><br/><br/>Do not share this with anyone."
        );

        Error = " OTP sent to your email";
            return Page();
        }

        if (action == "verify")
        {
            var savedOtp = HttpContext.Session.GetString("OTP");
            var savedEmail = HttpContext.Session.GetString("OTPEmail");

            if (Otp == savedOtp && Email == savedEmail)
            {
                // ✅ Login success
                HttpContext.Session.SetString("UserEmail", Email);

                // clear otp
                HttpContext.Session.Remove("OTP");
                HttpContext.Session.Remove("OTPEmail");

                return RedirectToPage("/Customer/Orders");
            }

            Error = " Invalid OTP";
            IsOtpSent = true;
            return Page();
        }

        return Page();
    }
}