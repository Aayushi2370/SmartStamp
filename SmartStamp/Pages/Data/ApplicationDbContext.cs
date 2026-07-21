using Microsoft.EntityFrameworkCore;
using SmartStamp.Models;   // ✅ IMPORTANT


namespace SmartStamp.Pages.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)   // ✅ FIX
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<AdminUser> Admins { get; set; }
       
        public DbSet<Notification> Notifications { get; set; }
        
    }
}