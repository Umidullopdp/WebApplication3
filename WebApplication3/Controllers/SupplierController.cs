using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class SupplierController : ControllerBase
    {
        //GET /api/suppliers/{supplierId}/products - Ta'minotchi mahsulotlarini olish
        [HttpGet("{supplierId}/products")]
        public ActionResult GetSupplierProducts(int supplierId)
        {
            if (supplierId <= 0)
            {
                return BadRequest("Noto'g'ri  Id");
            }
            else
            {
                return NotFound(" mahsulotlar topilmadi");
            }
        }
    }
}
