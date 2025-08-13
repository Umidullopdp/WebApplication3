using Microsoft.AspNetCore.Mvc;
using System;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        //GET /api/orders/{orderId}/items - Buyurtma tarkibini olish
        [HttpGet("{orderId}/items")]
        public IActionResult Index()
        {
            int orderId = 0;
            if (orderId <= 0)
            {
                return BadRequest("Noto'g'ri buyurtma ID.");
            }
            else
            {
                return NotFound("Buyurtma topilmadi.");
            }
        }



        //PUT /api/orders/{orderId}/status - Buyurtma statusini o'zgartirish
        [HttpPut("{orderId}/status")]
        public IActionResult UpdateOrderStatus(int orderId, string status)
        {
            if (orderId <= 0)
            {
                return BadRequest("Noto'g'ri buyurtma ID.");
            }
            else if (string.IsNullOrEmpty(status))
            {
                return BadRequest("Status bo'sh bo'lishi mumkin emas.");
            }
            else
            {
                return Ok("Buyurtma statusi yangilandi.");
            }
        }
        //GET /api/orders/date-range - Sana oralig'i bo'yicha buyurtmalar
        [HttpGet("date-range")] 
        public IActionResult GetOrdersByDateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                return BadRequest("Boshlanish sanasi tugash sanasidan katta bo'lishi mumkin emas.");
            }
            else
            {
                return NotFound("Buyurtmalar topilmadi.");
            }
        }
        //DELETE /api/orders/{orderId}/cancel - Buyurtmani bekor qilish
        [HttpDelete("{orderId}/cancel")]
        public IActionResult CancelOrder(int orderId)
        {
            if (orderId <= 0)
            {
                return BadRequest("Noto'g'ri buyurtma ID.");
            }
            else
            {
                return Ok("Buyurtma muvaffaqiyatli bekor qilindi.");
            }
        }
    }
}
