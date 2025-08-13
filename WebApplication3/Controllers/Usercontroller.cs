using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class Usercontroller : ControllerBase
    {
       
        [HttpGet("{userId}/orders")]
        public ActionResult ActionResult(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("Invalid user ID.");
            }
            else
            {
                // Simulate a case where the user is not found
                return NotFound("User not found.");
            }
        }
        //DELETE /api/cart/{userId}/clear - Savatni bo'shatish
        [HttpDelete("{userId}/clear")]
        public ActionResult ClearCart(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("UserId xato");
            }
            else
            {
                return Ok("Tozalandi");
            }
        }
        //GET /api/users/{userId}/wishlist - Istaklarlar ro'yxati
        [HttpGet("{userId}/wishlist")]  
        public ActionResult GetCart(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("Noto'g'ri foydalanuvchi Id si.");
            }
            else
            {
                return NotFound("Foydalanuvchi istaklar ro'yxati topilmadi.");
            }
        }
        //POST /api/cart/{userId}/checkout - Savatdan buyurtma berish
        [HttpPost("{userId}/checkout")]
        public ActionResult Checkout(int userId)
        {
            if (userId <= 0)
            {
                return BadRequest("Noto'g'ri foydalanuvchi Id si.");
            }
            else
            {
                return Ok("Buyurtma muvaffaqiyatli amalga oshirildi.");
            }
        }
        //PUT /api/users/{userId}/profile - Profil ma'lumotlarini yangilash
        [HttpPut("{userId}/profile")]
        public ActionResult UpdateProfile(int userId, string profileData)
        {
            if (userId <= 0)
            {
                return BadRequest("Noto'g'ri foydalanuvchi Id si.");
            }
            else if (string.IsNullOrEmpty(profileData))
            {
                return BadRequest("Profil ma'lumotlari bo'sh bo'lishi mumkin emas.");
            }
            else
            {
                return Ok("Profil ma'lumotlari muvaffaqiyatli yangilandi.");
            }
        }

    }
}
