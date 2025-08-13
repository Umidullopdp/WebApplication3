using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AddressController : ControllerBase
    {
        //GET /api/users/{userId}/addresses - Foydalanuvchi manzillarini olish
        [HttpGet("{userId}/addresses")]
        public ActionResult GetUserAddresses(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("Noto'g'ri foydalanuvchi ID.");
            }
            else
            {
                return NotFound("Foydalanuvchi manzillari topilmadi.");
            }
        }

    }
}
