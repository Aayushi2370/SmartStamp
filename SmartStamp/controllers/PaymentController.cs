using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;

namespace SmartStamp.Controllers
{
    [Route("api/payment")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly string key = "rzp_test_hp0QZGZXUKo8HV";
        private readonly string secret = "QBOcNSJZHzeW9A36b5KfchwH";

        public class PaymentRequest
        {
            public int Amount { get; set; }
        }

        [HttpPost("create-order")]
        public IActionResult CreateOrder([FromBody] PaymentRequest data)
        {
            try
            {
                if (data == null || data.Amount <= 0)
                {
                    return BadRequest(new { message = "Invalid amount" });
                }

                RazorpayClient client = new RazorpayClient(key, secret);

                var options = new Dictionary<string, object>
                {
                    { "amount", data.Amount * 100 },
                    { "currency", "INR" },
                    { "receipt", "order_" + DateTime.Now.Ticks }
                };

                Razorpay.Api.Order order = client.Order.Create(options);

                string orderId = order["id"].ToString();

                return Ok(new { orderId = orderId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}