using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SmartStamp.Models;
using SmartStamp.Pages.Data;

namespace SmartStamp.Pages
{
    public class ReceiptModel : PageModel
    {
        private readonly AppDbContext _context;

        public ReceiptModel(AppDbContext context)
        {
            _context = context;
        }

        public class OrderRequest
{
    public string? CustomerName { get; set; }

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    public int Quantity { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Image { get; set; }

    public string? TrackingNumber { get; set; }

    public Order? OrderData { get; set; }
}

        public async Task<IActionResult> OnPostSaveOrderAsync(OrderRequest req)
        {
            if (req == null)
            {
                return new JsonResult(new { success = false, message = "Request null" });
            }

            if (string.IsNullOrEmpty(req.Mobile) || req.Quantity <= 0)
            {
                return new JsonResult(new { success = false, message = "Invalid data" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                string mobile = req.Mobile.Trim();
                string name = req.CustomerName?.Trim() ?? "Customer";
                string addressText = req.Address?.Trim() ?? "N/A";

                var user = await _context.Users
                    .FirstOrDefaultAsync(x => x.PhoneNumber == mobile);

                if (user == null)
                {
                    user = new User
                    {
                        Name = name,
                        PhoneNumber = mobile,
                        CreatedAt = DateTime.Now,
                        IsActive = true
                    };

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                var address = new Address
                {
                    UserId = user.UserId,
                    FullAddress = addressText,
                    CreatedAt = DateTime.Now,
                    IsDefault = false
                };

                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                decimal stampPrice = 400;
                decimal subtotal = stampPrice * req.Quantity;
                decimal delivery = 50;
                decimal finalAmount = subtotal + delivery;

                var order = new Order
                {
                    UserId = user.UserId,
                    AddressId = address.AddressId,
                    OrderNumber = "ORD" + DateTime.Now.Ticks,
                    TotalAmount = subtotal,
                    DeliveryCharge = delivery,
                    FinalAmount = finalAmount,
                    Status = "Pending",
                    PaymentStatus = "Pending",
                    CreatedAt = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                var item = new OrderItem
                {
                    OrderId = order.OrderId,
                    StampDesignId = 1,
                    Quantity = req.Quantity,
                    UnitPrice = stampPrice,
                    TotalPrice = subtotal
                };

                _context.OrderItems.Add(item);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return new JsonResult(new
                {
                    success = true,
                    orderId = order.OrderId,
                    orderNumber = order.OrderNumber,
                    message = "Order Saved Successfully"
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                return new JsonResult(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}