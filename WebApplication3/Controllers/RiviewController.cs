using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RiviewController : ControllerBase
    {
        //POST /api/reviews/create - Mahsulotga sharh qoldirish
        [HttpPost("create")]
        public IActionResult Create()
        {
            int productId = 0; 
            string reviewText = ""; 
            if (productId <= 0)
            {
                return BadRequest("Noto'g'ri mahsulot ID.");
            }
            else if (string.IsNullOrEmpty(reviewText))
            {
                return BadRequest("Sharh matni bo'sh bo'lishi mumkin emas.");
            }
            else
            {
                return Ok("Sharh muvaffaqiyatli qo'shildi.");
            }
        }
    }
}
