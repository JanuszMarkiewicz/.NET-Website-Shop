using System;
using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Open"; 

        public ICollection<OrderItem> Items { get; set; }
    }
}
