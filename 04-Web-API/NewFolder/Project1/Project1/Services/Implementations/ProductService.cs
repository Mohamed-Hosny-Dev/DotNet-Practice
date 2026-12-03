using Project1.DTOs;
using Project1.Exceptions;
using Project1.Models;
using Project1.Repositories.Interfaces;
using Project1.Services.Interfaces;

namespace Project1.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IFileService _fileService;

        public ProductService(
            IGenericRepository<Product> productRepository,
            IFileService fileService)
        {
            _productRepository = productRepository;
            _fileService = fileService;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(MapToDto);
        }

        public async Task<ProductResponseDto> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Product with ID {id} was not found.");

            return MapToDto(product);
        }

        public async Task<ProductResponseDto> AddProductAsync(CreateProductDto dto)
        {
            string? imageUrl = null;
            if (dto.Image is not null)
            {
                imageUrl = await _fileService.UploadFileAsync(dto.Image, "products");
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CategoryId = dto.CategoryId,
                ImageUrl = imageUrl
            };

            await _productRepository.AddAsync(product);
            return MapToDto(product);
        }

        public async Task<ProductResponseDto> EditProductAsync(int id, UpdateProductDto dto)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Product with ID {id} was not found.");

            if (dto.Image is not null)
            {
                var newImageUrl = await _fileService.UploadFileAsync(dto.Image, "products");
                _fileService.DeleteFile(existingProduct.ImageUrl);
                existingProduct.ImageUrl = newImageUrl;
            }

            existingProduct.Name = dto.Name;
            existingProduct.Description = dto.Description;
            existingProduct.Price = dto.Price;
            existingProduct.Quantity = dto.Quantity;
            existingProduct.CategoryId = dto.CategoryId;

            await _productRepository.UpdateAsync(existingProduct);
            return MapToDto(existingProduct);
        }

        public async Task DeleteProductAsync(int id)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Product with ID {id} was not found.");

            _fileService.DeleteFile(existingProduct.ImageUrl);
            await _productRepository.DeleteAsync(existingProduct);
        }

        private static ProductResponseDto MapToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Quantity = p.Quantity,
            ImageUrl = p.ImageUrl,
            CategoryId = p.CategoryId
        };
    }
}