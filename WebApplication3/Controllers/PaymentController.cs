using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PaymentController : ControllerBase
    {
        //POST /api/payments/process - To'lovni amalga oshirish
        [HttpPost("process")]
        public IActionResult ProcessPayment(decimal amount, string paymentMethod)
        {
            if (amount <= 0)
            {
                return BadRequest("To'lov miqdori noto'g'ri");
            }
            else if (string.IsNullOrEmpty(paymentMethod))
            {
                return BadRequest("To'lov usuli tanlanmagan");
            }
            else
            {
                return Ok("To'lov muvaffaqiyatli amalga oshirildi");
            }
        }
    }
}
