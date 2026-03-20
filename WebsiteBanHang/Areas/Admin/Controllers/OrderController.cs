using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanHang.Models;
namespace WebsiteBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action Index: Hiển thị danh sách đơn hàng
        public async Task<IActionResult> Index()
        {
            // Lấy danh sách đơn hàng và bao gồm thông tin User để biết ai đặt
            var orders = await _context.Orders.Include(o => o.User).ToListAsync();
            return View(orders);
        }

        // Xem chi tiết đơn hàng (Nếu cần)
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null) return NotFound();
            return View(order);
        }
    }
}