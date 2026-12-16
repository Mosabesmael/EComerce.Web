using Application.DTOs.Product;
using Application.Interfasces;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace EC_Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task <ActionResult<IReadOnlyList< ProductDto>>> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById (int id)
        {
            var product = await _productService.GetById(id);
            if (product is null) return NotFound();
            return Ok(product);
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
        {
            try
            {
                var product = await _productService.CreatAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id , UpdateProductDto updateProductDto)
        {
            try
            {
                var product = await _productService.UpdateAsync(id, updateProductDto);
                if (!product) return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = "AdminOnly")]
        [HttpDelete("{id}")]
        public async Task<ActionResult>Delete (int id)
        {
            try
            {
                var product = await _productService.DeleteAsync(id);
                if (!product) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex )
            {
                return Conflict(ex.Message);
            }
        }





    }
}
