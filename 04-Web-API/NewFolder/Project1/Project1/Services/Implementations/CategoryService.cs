using Project1.DTOs;
using Project1.Exceptions;
using Project1.Models;
using Project1.Repositories.Interfaces;
using Project1.Services.Interfaces;

namespace Project1.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _categoryRepository;

        public CategoryService(IGenericRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
            });
        }
        public async Task<GeneralResponse<CategoryResponseDto>> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            GeneralResponse<CategoryResponseDto> generalResponse = new GeneralResponse<CategoryResponseDto>();
            if (category != null)
            {
                generalResponse.IsSuccess = true;
                generalResponse.Data = new CategoryResponseDto
                {
                    Id = category.Id,
                    Name = category.Name,
                };
            }
            else
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = null;
            }

            return generalResponse;
        }
        public async Task<CategoryResponseDto> AddCategoryAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
            };
            await _categoryRepository.AddAsync(category);
            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
            };
        }


        public async Task<CategoryResponseDto> EditCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var existingCategory = await _categoryRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Category with ID {id} was not found.");

            existingCategory.Name = dto.Name;

            await _categoryRepository.UpdateAsync(existingCategory);

            return new CategoryResponseDto
            {
                Id = existingCategory.Id,
                Name = existingCategory.Name,
            };
        }
        public async Task DeleteCategoryAsync(int id)
        {
            var existingCategory = await _categoryRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category with ID {id} was not found.");

            await _categoryRepository.DeleteAsync(existingCategory);
        }

    }
}
