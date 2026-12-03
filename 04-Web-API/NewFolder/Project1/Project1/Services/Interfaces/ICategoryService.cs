using Project1.DTOs;
namespace Project1.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync();
        Task<GeneralResponse<CategoryResponseDto>> GetCategoryByIdAsync(int id);
        Task<CategoryResponseDto> AddCategoryAsync(CreateCategoryDto dto);
        Task<CategoryResponseDto> EditCategoryAsync(int id, UpdateCategoryDto dto);
        Task DeleteCategoryAsync(int id);
    }
}
