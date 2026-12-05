using Application.DTOs.Category;
using Application.Interfasces;
using Domain.Entity;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class CategoryService : ICategoryServices
    {
        private ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryService(ICategoryRepository categoryRepository,IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }


        private CategoryDto ToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto createCategoryDto)
        {
            if (string.IsNullOrWhiteSpace(createCategoryDto.Name))
            {
                throw new ArgumentException("Category name cannot be empty.");
            }
            var category = new Category
            {
                Name = createCategoryDto.Name.Trim(),
                Description = createCategoryDto.Description
            };

            await _categoryRepository.AddAsync(category);
            return ToDto(category);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category =await _categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return false;
            }
            var product =await _productRepository.GetByCategory(id);
            if (product.Any())
            {
                throw new InvalidOperationException("Cannot delete category with associated products.");
            }
            await _categoryRepository.DeleteAsync(category);
            return true;

        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(ToDto).ToList();
        }

        public async  Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return null;
            }else
            {
                return ToDto(category);
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateCategoryDto updateCategoryDto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category is null)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(updateCategoryDto.Name))
            {
                throw new ArgumentException("Category name cannot be empty.");
            }
            category.Name = updateCategoryDto.Name;
            category.Description = updateCategoryDto.Description;
            await _categoryRepository.UpdateAsync(category);
            return true;
            
        }
    }
}
