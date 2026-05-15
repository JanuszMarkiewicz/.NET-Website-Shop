using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        public ProductController(AppDbContext db) { _db = db; }

        // GET: /Product
        [HttpGet]
        public async Task<IActionResult> Index(string q = null)
        {
            var query = _db.Products.AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(p => p.Stock > 0);
            }

            if (!string.IsNullOrEmpty(q))
                query = query.Where(p => p.Name.Contains(q) || p.Description.Contains(q));

            var list = await query.ToListAsync();
            ViewData["Query"] = q;
            return View(list);
        }

        // GET: /Product/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();

            if (!User.IsInRole("Admin") && p.Stock <= 0)
                return NotFound();

            return View(p);
        }
    }
}
