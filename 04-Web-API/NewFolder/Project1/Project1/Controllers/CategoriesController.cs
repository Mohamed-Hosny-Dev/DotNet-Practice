using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project1.DTOs;
using Project1.Services.Interfaces;

namespace Project1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]

        public async Task<IActionResult> GetAll()
        { 
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }
        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoryResponse = await _categoryService.GetCategoryByIdAsync(id);
            if (!categoryResponse.IsSuccess)
                return NotFound(new { Message = $"Category with ID {id} was not found." });
            return Ok(categoryResponse.Data);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] CreateCategoryDto dto)
        { 
            var createdCategory = await _categoryService.AddCategoryAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdCategory.Id }, createdCategory);
        }
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> EditCategory(int id, [FromBody] UpdateCategoryDto dto)
        {
            await _categoryService.EditCategoryAsync(id, dto);
            return NoContent();
        }
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            
            return NoContent();
        }
    }
}
