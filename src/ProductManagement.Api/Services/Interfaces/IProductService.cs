using ProductManagement.Api.DTOs;

namespace ProductManagement.Api.Services.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync();

    Task<ProductResponse?> GetByIdAsync(int id);

    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request);

    Task<bool> DeleteAsync(int id);
}