using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartStamp.DTOs;
using SmartStamp.Pages.Data;
using SmartStamp.Services;

namespace SmartStamp.Controllers
{
    [ApiController]
    [Route("api/order")]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly NotificationService _notificationService;
        private readonly EmailService _emailService;

        public OrderController(
            AppDbContext context,
            NotificationService notificationService,
            EmailService emailService)
        {
            _context = context;
            _notificationService = notificationService;
            _emailService = emailService;
        }

        public class OrderRequest
        {
            public string? CustomerName { get; set; }
            public string? Mobile { get; set; }
            public string? Email { get; set; }
            public string? Address { get; set; }
            public int Quantity { get; set; }
            public decimal TotalAmount { get; set; }
            public string? PaymentStatus { get; set; }
            public string? PaymentId { get; set; }

            public string? Image { get; set; }
        }

        [HttpPost("save")]
        public async Task<IActionResult> SaveOrder([FromBody] OrderRequest req)
        {
       
            if (req == null || req.Quantity <= 0)
            {
                return BadRequest("Invalid Data");
            }

      
            string finalEmail =
                string.IsNullOrWhiteSpace(req.Email)
                ? ""
                : req.Email.Trim();

            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.PhoneNumber == req.Mobile);

         
            if (user == null)
            {
                user = new User
                {
                    Name = req.CustomerName?.Trim() ?? "Unknown",

                    PhoneNumber =
                        req.Mobile?.Trim() ?? "",

                    Username =
                        req.CustomerName?.Trim() ?? "",

                    Email = finalEmail,

                    CreatedAt = DateTime.Now,

                    IsActive = true
                };

                _context.Users.Add(user);

                await _context.SaveChangesAsync();
            }
            else
            {
                // UPDATE USER
                user.Name =
                    req.CustomerName?.Trim()
                    ?? user.Name;

                user.Username =
                    req.CustomerName?.Trim()
                    ?? user.Username;

                // UPDATE EMAIL
                if (!string.IsNullOrWhiteSpace(req.Email))
                {
                    user.Email = finalEmail;
                }

                await _context.SaveChangesAsync();
            }

            // ADDRESS
            var address = new Address
            {
                UserId = user.UserId,

                FullAddress =
                    req.Address?.Trim() ?? "",

                CreatedAt = DateTime.Now
            };

            _context.Add(address);

            await _context.SaveChangesAsync();

            // PRICE
            decimal subtotal = 400 * req.Quantity;

            decimal finalAmount = subtotal + 50;

            // ORDER
            var order = new Order
            {
                UserId = user.UserId,

                AddressId = address.AddressId,

                OrderNumber =
                    "ORD" + DateTime.Now.Ticks,

                TotalAmount = subtotal,

                DeliveryCharge = 50,

                FinalAmount = finalAmount,

                Status = "Pending",

                PaymentStatus =
                    req.PaymentStatus ?? "Paid",

                PaymentId =
                    req.PaymentId ?? "",

                // IMPORTANT
                Email = finalEmail,

                CreatedAt = DateTime.Now,

                Name =
                    req.CustomerName?.Trim() ?? "",

                Image =
                    req.Image ?? ""
            };

            _context.Add(order);

            await _context.SaveChangesAsync();

            // SESSION
            HttpContext.Session.SetString(
                "UserEmail",
                finalEmail
            );

            // APP NOTIFICATION
            var userKey =
                user.Username ?? user.PhoneNumber;

            _notificationService.AddNotification(
                userKey,
                "Order Generated",
                $"Your order {order.OrderNumber} has been placed successfully"
            );

            // EMAIL NOTIFICATION
            if (!string.IsNullOrWhiteSpace(finalEmail))
            {
                await _emailService.SendEmail(
                    finalEmail,
                    "Order Confirmed 🎉",
                    $@"
                    Dear {req.CustomerName},

                    Your order {order.OrderNumber}
                    has been placed successfully.

                    Payment Status: Paid

                    Thank you for choosing Stamp Urgent.
                    "
                );
            }

            return Ok(new
            {
                orderNumber = order.OrderNumber
            });
        }
    }
}