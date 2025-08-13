using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class ProductController : ControllerBase
    {
    
        //GET /api/products/{productId}/reviews - Mahsulot uchun barcha sharhlarni olish
        [HttpGet("{productId}/reviews")]
        public ActionResult GetProductReviews(int productId)
        {
            if (productId <= 0)
            {
                return BadRequest("Noto'g'ri mahsulot ID.");
            }
            else
            {
                return NotFound("Mahsulot topilmadi.");
            }
        }
        //GET /api/products/search - Mahsulotlarni qidirish (query parameter)
        [HttpGet("search")]
        public ActionResult SearchProducts(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                return BadRequest("Qidiruv so'rovi bo'sh bo'lishi mumkin emas.");
            }
            else
            {
                return NotFound("Mahsulotlar topilmadi.");
            }
        }
        //PUT /api/products/{productId}/stock - Mahsulot zaxirasini yangilash
        [HttpPut("{productId}/stock")]
        public IActionResult UpdateProductStock(int productId, int stock)
        {
            if (productId <= 0)
            {
                return BadRequest("Noto'g'ri mahsulot ID.");
            }
            else if (stock < 0)
            {
                return BadRequest("Zaxira soni manfiy bo'lishi mumkin emas.");
            }
            else
            {
                return Ok("Mahsulot zaxirasi yangilandi.");
            }
        }

        //GET /api/products/top-rated - Eng yuqori baholangan mahsulotlar
        [HttpGet("top-rated")]
            public ActionResult GetTopRatedProducts()
        {
            return Ok("Eng yuqori baholangan mahsulotlar muvaffaqiyatli olindi.");
        }


    }
}
