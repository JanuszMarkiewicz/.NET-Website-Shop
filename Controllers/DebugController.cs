using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Security;

namespace WebApplication1.Controllers
{
    public class DebugController : Controller
    {
        private readonly AppDbContext _db;
        public DebugController(AppDbContext db) { _db = db; }

        [HttpGet("/Debug/Users")]
        public async Task<IActionResult> Users()
        {
            var users = await _db.Users.ToListAsync();
            return Json(users.Select(u => new { u.Id, u.Username, u.Email, u.Role, u.PasswordHash }));
        }

        [HttpGet("/Debug/Verify")]
        public async Task<IActionResult> Verify(string username, string password)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null) return Json(new { ok = false, reason = "no user" });
            bool ok = PasswordHelper.VerifyHashedPassword(user.PasswordHash, password);
            return Json(new { ok, username = user.Username, passwordHash = user.PasswordHash });
        }
    }
}
