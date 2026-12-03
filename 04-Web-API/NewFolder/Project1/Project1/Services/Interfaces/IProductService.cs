using Project1.DTOs;

namespace Project1.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync();
        Task<ProductResponseDto?> GetProductByIdAsync(int id);
        Task<ProductResponseDto> AddProductAsync(CreateProductDto dto);
        Task<ProductResponseDto> EditProductAsync(int id, UpdateProductDto dto);
        Task DeleteProductAsync(int id);
    }
}
