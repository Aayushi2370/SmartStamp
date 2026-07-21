using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartStamp.Pages.Data;
using SmartStamp.Models;
using SmartStamp.Services;
using Microsoft.Extensions.Logging;

namespace SmartStamp.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;
private readonly NotificationService _notificationService;
private readonly EmailService _emailService;
private readonly ILogger<AdminController> _logger;

       public AdminController(
    AppDbContext context,
    NotificationService notificationService,
    EmailService emailService,
    ILogger<AdminController> logger)
{
    _context = context;
    _notificationService = notificationService;
    _emailService = emailService;
    _logger = logger;
}

        //  LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AdminUser login)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(x =>
                    x.Username == login.Username &&
                    x.Password == login.Password);

            if (admin == null)
                return Unauthorized(new { message = "Invalid login" });

            return Ok(new { success = true });
        }

        //  GET ORDERS
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            var result = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    orderId = o.OrderId,
                    orderNumber = o.OrderNumber ?? "N/A",
                    finalAmount = o.FinalAmount,
                    status = o.Status ?? "Pending",

                    //  NAME FIX
                    name = o.Name ?? (o.User != null ? o.User.Name : "No Name"),

                    user = o.User == null ? null : new
                    {
                        phoneNumber = o.User.PhoneNumber ?? "N/A"
                    }
                })
                .ToListAsync();

            return Ok(result);
        }

        //  DASHBOARD
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            var totalOrders = await _context.Orders.CountAsync();
            var totalUsers = await _context.Users.CountAsync();
            var totalRevenue = await _context.Orders.SumAsync(x => x.FinalAmount);

            var todayOrders = await _context.Orders
                .Where(x => x.CreatedAt.Date == DateTime.Today)
                .CountAsync();

            return Ok(new
            {
                totalOrders,
                totalUsers,
                totalRevenue,
                todayOrders
            });
        }

        [HttpGet("notifications/count")]
        public async Task<IActionResult> GetNotificationCount(string email)
        {
            var count = await _context.Notifications
                .Where(n => n.UserEmail == email)
                .CountAsync();

            return Ok(new { count });
        }

       
        [HttpPost("update-status")]
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.User)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);

                if (order == null)
                    return NotFound();

                order.Status = status ?? "Pending";
                await _context.SaveChangesAsync();

                var userEmail = order.Email 
                ?? order.User?.Email 
                ?? "";

                _logger.LogInformation(
    "EMAIL => {Email}",
    userEmail
);

_logger.LogInformation(
    "STATUS => {Status}",
    status
);

                if (!string.IsNullOrEmpty(userEmail))
                {
                    _notificationService.AddNotification(
                        userEmail,
                        "Order Update",
                        $"Your order {order.OrderNumber} is now {status}"
                    );
                }

             
                if (!string.IsNullOrEmpty(userEmail))
                {
                    string subject = "";
                    string message = "";

                    //  STATUS BASED EMAIL
                    if (status == "Processing")
                    {
                        subject = "Order In Processing ";
                        message = $"Your order {order.OrderNumber} is now being processed.";
                    }
                    else if (status == "Out for Delivery")
                    {
                        subject = "Out for Delivery ";
                        message = $"Your order {order.OrderNumber} is out for delivery.";
                    }
                    else if (status == "Delivered" || status == "Complete")
                    {
                        subject = "Order Completed ";
                        message = $"Your order {order.OrderNumber} has been successfully delivered.";
                    }

                    if (!string.IsNullOrEmpty(subject))
                    {
                        await _emailService.SendEmail(userEmail, subject, message);
                    }
                }

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpGet("order-by-number")]
public async Task<IActionResult> GetOrderByNumber(string orderNumber)
{
    var order = await _context.Orders
        .Include(o => o.User)
        .Include(o => o.Address)
        .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

    if (order == null)
        return NotFound();

    return Ok(new
    {
        orderNumber = order.OrderNumber,
        createdAt = order.CreatedAt,
        name = order.Name ?? order.User.Name,
        mobile =
            order.User != null
                ? order.User.PhoneNumber ?? "N/A"
                : "N/A",

        address =
            order.Address != null
                ? order.Address.FullAddress ?? "N/A"
                : "N/A",
        quantity = 1,
        finalAmount = order.FinalAmount,

        image = order.Image   // MUST HAVE
    });
}

  [HttpPost("save-tracking")]
public async Task<IActionResult> SaveTracking(
    int orderId,
    string trackingNumber,
    string courier
)
{
    var order = await _context.Orders
        .FirstOrDefaultAsync(x => x.OrderId == orderId);

    if(order == null)
        return NotFound();

    order.TrackingNumber = trackingNumber;
    order.CourierPartner = courier;

    await _context.SaveChangesAsync();

    return Ok(new { success = true });
}

   [HttpGet("order-by-id")]
public async Task<IActionResult> GetOrderById(int id)
{
    var order = await _context.Orders
        .Include(o => o.User)
        .Include(o => o.Address)
        .FirstOrDefaultAsync(o => o.OrderId == id);

    if(order == null)
        return NotFound();

    return Ok(new
    {
        orderId = order.OrderId,
        orderNumber = order.OrderNumber,
        createdAt = order.CreatedAt,

        customerName =
            order.Name ??
            (order.User != null ? order.User.Name : "N/A"),

        mobile =
            order.User != null
                ? order.User.PhoneNumber
                : "N/A",

        address =
            order.Address != null
                ? order.Address.FullAddress
                : "N/A",

        quantity = 1,

        finalAmount = order.FinalAmount,

        image = order.Image
    });
}
    }
    
}






