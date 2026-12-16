using Application.DTOs.Category;
using Application.Interfasces;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO.Compression;

namespace EC_Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryServices _categoryServices;

        public CategoriesController(ICategoryServices categoryServices)
        {
            _categoryServices = categoryServices;
        }

        [HttpGet]
        public async Task<ActionResult <IReadOnlyList<CategoryDto>>> GetAll()
        {
            var categories = await _categoryServices.GetAllAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById (int id)
        {
            var category = await _categoryServices.GetByIdAsync(id);
            if (category is null) return NotFound();
            return Ok(category);
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto createCategoryDto)
        {
            try
            {
                var category = await _categoryServices.CreateAsync(createCategoryDto);
                return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);

            }
            catch (ArgumentException ex)
            {
                return BadRequest( ex.Message ); 
            }
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update (int id , UpdateCategoryDto updateCategoryDto)
        {
            try
            {
                var category = await _categoryServices.UpdateAsync(id, updateCategoryDto);
                if (!category) return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete (int id)
        {
            try
            {
                var category = await _categoryServices.DeleteAsync(id);
                if (!category) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

    }
}
