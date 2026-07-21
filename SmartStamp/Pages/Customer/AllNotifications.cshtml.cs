using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using SmartStamp.Pages.Data;    
using SmartStamp.Models;    
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Cosmos_Stamp.Pages.Customer  
{
    public class AllNotificationsModel : PageModel
    {
        private readonly AppDbContext _context;

        public AllNotificationsModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Notification> Notifications { get; set; } = new();

        public IActionResult OnGet()
    {
        var username = HttpContext.Session.GetString("CustomerUser");

        if (string.IsNullOrEmpty(username))
            return RedirectToPage("/Customer/Login");

        Notifications = _context.Notifications
          .AsNoTracking()
            .Where(n => n.UserEmail == username)  
            .OrderByDescending(n => n.CreatedAt)
            .ToList();

        return Page();
    }
        }
    }
