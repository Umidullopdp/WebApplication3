using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class CategoryController : ControllerBase
    {
        //GET /api/products/category/{categoryId} - Kategoriya bo'yicha mahsulotlarni olish
        [HttpGet("{categoryId}")]
        public ActionResult GetProductsByCategory(int categoryId)
        {
            if (categoryId <= 0)
            {
                return BadRequest("Bu Id noto'g'ri");
            }
            else
            {
                return NotFound("Category not found.");
            }
        }
        //GET /api/categories/tree - Kategoriyalar daraxtini olish
        [HttpGet("tree")]
        public ActionResult GetCategoryTree()
        {
            return Ok("Kategoriyalar daraxti muvaffaqiyatli olindi.");
        }


    }
}
