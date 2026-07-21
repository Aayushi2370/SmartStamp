using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartStamp.Pages.Data;
using SmartStamp.DTOs;
using Microsoft.EntityFrameworkCore;
using SmartStamp.Constants;

namespace Cosmos_Stamp.Pages.Customer
{
    public class MyProfileModel : PageModel
    {
        private readonly AppDbContext _context;

        public MyProfileModel(AppDbContext context)
        {
            _context = context;
        }
[BindProperty]
public new User? User { get; set; }

        // =========================
        // GET PROFILE
        // =========================
        public async Task<IActionResult> OnGetAsync()
        {
            var email =  HttpContext.Session.GetString(SessionKeys.UserEmail);

            // NOT LOGGED IN
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToPage("/Customer/Verify");
            }

            // GET USER
            User = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);

            // USER NOT FOUND
            if (User == null)
            {
                User = new User();
            }

            return Page();
        }

        // =========================
        // UPDATE PROFILE
        // =========================
        public async Task<IActionResult> OnPostAsync()
        {
            if (User == null)
            {
                return RedirectToPage("/Customer/Dashboard");
            }

            // FIND EXISTING USER
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.UserId == User.UserId);

            if (existingUser == null)
            {
                return RedirectToPage("/Customer/Dashboard");
            }

     

                        // UPDATE DATA
                existingUser.Name = User.Name?.Trim() ?? "";

                existingUser.PhoneNumber =
                    User.PhoneNumber?.Trim() ?? "";

                existingUser.DateOfBirth =
                    User.DateOfBirth;

                var newAadhaar = User.AadhaarNumber?.Trim() ?? "";

// Aadhaar masking as per security review
if (!string.IsNullOrWhiteSpace(newAadhaar))
{
    string maskedAadhaar;

    if (newAadhaar.Length == 12 &&
        newAadhaar.All(char.IsDigit))
    {
        maskedAadhaar =
            "XXXXXXXX" + newAadhaar.Substring(8);
    }
    else
    {
        maskedAadhaar = newAadhaar;
    }

    if (existingUser.AadhaarNumber != maskedAadhaar)
    {
        existingUser.IsAadhaarVerified = false;
    }

    existingUser.AadhaarNumber = maskedAadhaar;
}

            // SAVE
            await _context.SaveChangesAsync();

            // UPDATE SESSION EMAIL
            HttpContext.Session.SetString(
    "UserEmail",
    existingUser.Email ?? ""
);

            TempData["msg"] = "Profile Updated Successfully";

            return RedirectToPage();
        }
    }
}