using Application.DTOs.Category;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfasces
{
    public interface ICategoryServices
    {

        Task<CategoryDto?> GetByIdAsync(int id);
        Task<IReadOnlyList<CategoryDto>> GetAllAsync();
        Task<CategoryDto> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<bool> UpdateAsync (int id, UpdateCategoryDto updateCategoryDto);
        Task<bool> DeleteAsync (int id);


    }
}
