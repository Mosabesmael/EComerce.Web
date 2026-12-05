using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Cart
{
    public class CartItemDto
    {
        public  int  Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

    }
}
