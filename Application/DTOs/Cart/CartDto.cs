using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Cart
{
    public class CartDto
    {
        public int Id { get; set; }
        public IReadOnlyList<CartItemDto> Items { get; set; } = Array.Empty<CartItemDto>();


    }
}
