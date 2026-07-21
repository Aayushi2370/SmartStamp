using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartStamp.Pages.Data;
using SmartStamp.Services;
using System.Security.Cryptography;
using SmartStamp.DTOs;
using SmartStamp.Constants;

namespace SmartStamp.Controllers
{
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public CustomerController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        private async Task<User?> GetLoggedInUserAsync()
        {
            var email =HttpContext.Session.GetString(SessionKeys.UserEmail);

            if (string.IsNullOrEmpty(email))
                return null;

            return await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        private static bool IsValidAadhaarNumber(string? aadhaar)
        {
            if (string.IsNullOrWhiteSpace(aadhaar))
                return false;

            aadhaar = aadhaar.Trim();

            if (aadhaar.Length != 12 || !aadhaar.All(char.IsDigit))
                return false;

            if (aadhaar[0] is '0' or '1')
                return false;

            return true;
        }

        [HttpPost("aadhaar/send-otp")]
        public async Task<IActionResult> SendAadhaarOtp([FromBody] AadhaarVerifyRequest request)
        {
            var user = await GetLoggedInUserAsync();

            if (user == null)
                return Unauthorized(new { message = "Login required" });

            if (!IsValidAadhaarNumber(request.AadhaarNumber))
                return BadRequest(new { message = "Enter a valid 12-digit Aadhaar number" });

            var aadhaar = request.AadhaarNumber!.Trim();

            var alreadyUsed = await _context.Users
                .AnyAsync(x =>
                    x.AadhaarNumber == aadhaar &&
                    x.UserId != user.UserId);

            if (alreadyUsed)
                return BadRequest(new { message = "This Aadhaar is already linked to another account" });

            var otp = RandomNumberGenerator
                .GetInt32(100000, 999999)
                .ToString();

            HttpContext.Session.SetString("AadhaarOtp", otp);
            HttpContext.Session.SetString("PendingAadhaar", aadhaar);

            HttpContext.Session.SetString(
                "OtpCreatedTime",
                DateTime.Now.ToString()
            );

            HttpContext.Session.SetInt32(
                "OtpRetryCount",
                0
            );

            await _emailService.SendEmail(
                user.Email!,
                "Aadhaar Verification OTP",
                $"Your Aadhaar verification OTP is: <b>{otp}</b><br/><br/>Do not share this with anyone."
            );

            return Ok(new
            {
                success = true,
                message = "OTP sent to your registered email"
            });
        }

        [HttpPost("aadhaar/verify-otp")]
        public async Task<IActionResult> VerifyAadhaarOtp([FromBody] AadhaarOtpRequest request)
        {
            var user = await GetLoggedInUserAsync();

            if (user == null)
                return Unauthorized(new { message = "Login required" });

            var savedOtp = HttpContext.Session.GetString("AadhaarOtp");
            var pendingAadhaar = HttpContext.Session.GetString("PendingAadhaar");

            if (string.IsNullOrEmpty(savedOtp) || string.IsNullOrEmpty(pendingAadhaar))
                return BadRequest(new { message = "Please click Verify first to receive OTP" });

            var createdTimeString =
                HttpContext.Session.GetString("OtpCreatedTime");

            if (string.IsNullOrEmpty(createdTimeString))
            {
                return BadRequest(new
                {
                    message = "OTP expired"
                });
            }

            var createdTime = DateTime.Parse(createdTimeString);

            if (DateTime.Now > createdTime.AddMinutes(5))
            {
                HttpContext.Session.Remove("AadhaarOtp");
                HttpContext.Session.Remove("PendingAadhaar");
                HttpContext.Session.Remove("OtpCreatedTime");
                HttpContext.Session.Remove("OtpRetryCount");

                return BadRequest(new
                {
                    message = "OTP expired. Please request a new OTP."
                });
            }

            if (!IsValidAadhaarNumber(request.AadhaarNumber) ||
                request.AadhaarNumber!.Trim() != pendingAadhaar)
            {
                return BadRequest(new
                {
                    message = "Aadhaar number does not match"
                });
            }

            if (request.Otp != savedOtp)
            {
                var retryCount =
                    HttpContext.Session.GetInt32(
                        "OtpRetryCount"
                    ) ?? 0;

                retryCount++;

                HttpContext.Session.SetInt32(
                    "OtpRetryCount",
                    retryCount
                );

                if (retryCount >= 5)
                {
                    HttpContext.Session.Remove("AadhaarOtp");
                    HttpContext.Session.Remove("PendingAadhaar");
                    HttpContext.Session.Remove("OtpCreatedTime");
                    HttpContext.Session.Remove("OtpRetryCount");

                    return BadRequest(new
                    {
                        message = "Maximum attempts exceeded. Please request a new OTP."
                    });
                }

                return BadRequest(new
                {
                    message = $"Invalid OTP. Attempts left: {5 - retryCount}"
                });
            }

            user.AadhaarNumber =
                "XXXXXXXX" + pendingAadhaar.Substring(8);

            user.IsAadhaarVerified = true;

            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("AadhaarOtp");
            HttpContext.Session.Remove("PendingAadhaar");
            HttpContext.Session.Remove("OtpCreatedTime");
            HttpContext.Session.Remove("OtpRetryCount");

            return Ok(new
            {
                success = true,
                message = "Aadhaar verified successfully"
            });
        }


        [HttpGet("track")]
        public async Task<IActionResult> Track(string tracking)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(x =>
                    x.TrackingNumber == tracking);

            if (order == null)
            {
                return NotFound(new
                {
                    message = "Tracking not found"
                });
            }

            return Ok(new
            {
                orderNumber = order.OrderNumber,
                status = order.Status,
                courier = order.CourierPartner,
                tracking = order.TrackingNumber
            });
        }

        [HttpGet("order-by-number")]
        public async Task<IActionResult> GetOrderByNumber(string orderNumber)
        {
            var email = HttpContext.Session.GetString(SessionKeys.UserEmail);

            if (string.IsNullOrEmpty(email))
                return Unauthorized(new { message = "Login required" });

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Address)
                .FirstOrDefaultAsync(o =>
                    o.OrderNumber == orderNumber &&
                    (o.Email == email ||
                     (o.User != null && o.User.Email == email)));

            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(new
            {
                orderNumber = order.OrderNumber,
                createdAt = order.CreatedAt,
                customerName = order.Name ?? order.User?.Name ?? "N/A",
                name = order.Name ?? order.User?.Name ?? "N/A",
                mobile = order.User != null
                    ? order.User.PhoneNumber ?? "N/A"
                    : "N/A",
                address = order.Address != null
                    ? order.Address.FullAddress ?? "N/A"
                    : "N/A",
                quantity = 1,
                finalAmount = order.FinalAmount,
                totalAmount = order.FinalAmount,
                image = order.Image
            });
        }
    }
}