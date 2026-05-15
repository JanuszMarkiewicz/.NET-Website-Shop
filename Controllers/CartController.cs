using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly AppDbContext _db;
        public CartController(AppDbContext db) { _db = db; }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        public async Task<IActionResult> Index()
        {
            var items = await _db.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == CurrentUserId)
                .ToListAsync();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int qty = 1)
        {
            var product = await _db.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var existing = await _db.CartItems.FirstOrDefaultAsync(ci => ci.UserId == CurrentUserId && ci.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                _db.CartItems.Add(new CartItem { UserId = CurrentUserId, ProductId = productId, Quantity = qty });
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _db.CartItems.FindAsync(id);
            if (item == null) return NotFound();
            if (item.UserId != CurrentUserId) return Forbid();
            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var items = await _db.CartItems.Include(ci => ci.Product).Where(ci => ci.UserId == CurrentUserId).ToListAsync();
            if (!items.Any()) return RedirectToAction(nameof(Index));

            var order = new Order { UserId = CurrentUserId, Status = "Placed", CreatedAt = DateTime.UtcNow, Items = new List<OrderItem>() };
            foreach (var ci in items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Product.Price
                });

                if (ci.Product.Stock >= ci.Quantity) ci.Product.Stock -= ci.Quantity;
            }
            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(items);
            await _db.SaveChangesAsync();
            return RedirectToAction("Details", "Order", new { id = order.Id });
        }
    }
}
