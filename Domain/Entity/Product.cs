using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entity
{
    public  class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public string ? Description { get; set; }
        public int CategoryId { get; set; }


        public ICollection<CartItem> CartItems = new List<CartItem>();
        public Category Category { get; set; } = null!;
    }
}
