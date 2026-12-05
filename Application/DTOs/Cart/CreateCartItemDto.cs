using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Cart
{
    public class CreateCartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }

    }
}
