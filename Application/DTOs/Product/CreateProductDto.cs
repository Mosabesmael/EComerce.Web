using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Product
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public decimal Price  { get; set; }



    }
}
