using Application.DTOs.Product;
using Application.Interfasces;
using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICategoryRepository _categoryRepository;
        public ProductService(
            IProductRepository productRepository ,
            ICategoryRepository categoryRepository ,
            ICartItemRepository cartItemRepository)
        {
            _cartItemRepository = cartItemRepository;
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }


        private ProductDto ToDto (Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Stock = product.Stock,
                Price = product.Price,
                CategoryId = product.CategoryId
            };
        }
        public async Task<ProductDto> CreatAsync(CreateProductDto createProductDto)
        {
            if (string.IsNullOrWhiteSpace(createProductDto.Name))
            {
                throw new ArgumentException("Product name cannot be empty.");
            }
            if (createProductDto.Price <= 0)
            {
                throw new ArgumentException("Price must be > 0");
            }
            if (createProductDto.Stock < 0)
            {
                throw new ArgumentException("Stock cannot be negative.");
            }
            var category = await _categoryRepository.GetByIdAsync(createProductDto.CategoryId);
            if (category is null)
            {
                throw new ArgumentException("Category not found.");
            }

            var product = new Product
            {
                Price = createProductDto.Price,
                Name = createProductDto.Name,
                CategoryId = createProductDto.CategoryId,
                Description = createProductDto.Description,
                Stock = createProductDto.Stock
            };
            await _productRepository.AddAsync(product);
            return ToDto(product);

        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return false;
            }
            if (await _cartItemRepository.ExistsByProductIdAsync(id))
            {
                throw new InvalidOperationException(
                    "Cannot delete a product that exists in a cart.");
            }

            await _productRepository.DeleteAsync(product);
            return true;


        }

        public async Task<IReadOnlyList<ProductDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(ToDto).ToList();
           
        }

        public async Task<ProductDto?> GetById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if ( product is null)
            {
                return null;
            }

            return ToDto(product);
            
        }

        public async Task<bool> UpdateAsync(int id , UpdateProductDto updateProductDto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product is null)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(updateProductDto.Name))
            {
                throw new ArgumentException("Product name cannot be empty.");
            }
            if (updateProductDto.Price <= 0)
            {
                throw new ArgumentException("Price must be > 0");
            }
            if (updateProductDto.Stock < 0)
            {
                throw new ArgumentException("Stock cannot be negative.");
            }
            var category = await _categoryRepository.GetByIdAsync(updateProductDto.CategoryId);
            if (category is null)
            {
                throw new ArgumentException("Category not found.");
            }
            product.Name = updateProductDto.Name;
            product.Price = updateProductDto.Price;
            product.Description = updateProductDto.Description;
            product.Stock = updateProductDto.Stock;
            product.CategoryId = updateProductDto.CategoryId;

            await _productRepository.UpdateAsync(product);
            return true;

        }
    }
}
