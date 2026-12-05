using Application.DTOs.Product;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfasces
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetById(int id);
        Task<ProductDto> CreatAsync(CreateProductDto createProductDto);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(int id , UpdateProductDto updateProductDto);
    }
}
