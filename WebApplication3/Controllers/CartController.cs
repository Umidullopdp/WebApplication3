using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CartController : ControllerBase
    {
        //POST /api/cart/add - Savatga mahsulot qo'shish
        [HttpPost("add")]
        public ActionResult AddToCart(int productId, int quantity)
        {
            if (productId <= 0 || quantity <= 0)
            {
                return BadRequest("Mahsulot miqdori topilmadi");
            }
            else
            {
                return Ok("qo'shildi");
            }
        }
    }
}
