using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Security;

namespace WebApplication1.Data
{
    public class DbInitializer
    {
        private readonly AppDbContext _db;
        public DbInitializer(AppDbContext db) { _db = db; }

        public async Task InitializeAsync()
        {
            await _db.Database.MigrateAsync();

            if (!await _db.Users.AnyAsync(u => u.Username == "admin"))
            {
                var pwd = PasswordHelper.HashPassword("Admin123!");
                var admin = new User { Username = "admin", Email = "admin@example.com", PasswordHash = pwd, Role = "Admin" };
                _db.Users.Add(admin);
            }

            if (!await _db.Products.AnyAsync())
            {
                _db.Products.AddRange(
                    new Product { Name = "Przykładowy produkt A", Description = "Opis A", Price = 19.99M, Stock = 10 },
                    new Product { Name = "Przykładowy produkt B", Description = "Opis B", Price = 49.5M, Stock = 5 }
                );
            }

            await _db.SaveChangesAsync();
        }
    }
}
