using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using SmartStamp.Pages.Data;
using SmartStamp.Models;
using System.Collections.Generic;
using System.Linq;
using SmartStamp.Constants;
using Microsoft.EntityFrameworkCore;

namespace Cosmos_Stamp.Pages.Customer

{
    public class DashboardModel : PageModel
    {
        private readonly AppDbContext _context;

        public DashboardModel(AppDbContext context)
        {
            _context = context;
        }

        public string? Username { get; set; }

        public List<Notification> Notifications { get; set; } = new();

        public IActionResult OnGet()
        {
            
            var email = HttpContext.Session.GetString(SessionKeys.UserEmail);

            
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToPage("/Customer/Login");
            }

          
            var user = _context.Users
    .AsNoTracking()
    .FirstOrDefault(x => x.Email == email);
            
            Username = user?.Name ?? email;

      Notifications = _context.Notifications
    .AsNoTracking()
    .Where(n => n.UserEmail == email)
    .OrderByDescending(n => n.CreatedAt)
    .Take(5)
    .ToList();

            return Page();
        }
    }
}