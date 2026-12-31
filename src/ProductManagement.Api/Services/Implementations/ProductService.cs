using Microsoft.EntityFrameworkCore;
using ProductManagement.Api.Data;
using ProductManagement.Api.DTOs;
using ProductManagement.Api.Entities;
using ProductManagement.Api.Services.Interfaces;

namespace ProductManagement.Api.Services.Implementations;

public class ProductService : IProductService
{
    private readonly ProductManagementDbContext _context;

    public ProductService(ProductManagementDbContext context)
    {
        _context = context;
    }
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync()
    {
        var products = await _context.Products
            .AsNoTracking()
            .ToListAsync();

        return products.Select(product => new ProductResponse
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedDate = product.CreatedDate
        }).ToList();
    } 

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == id);

       if(product is null)
        {
            return null;
        }

        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedDate = product.CreatedDate
        };

    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        // 1. Map request DTO to Product entity
        var product = new Product
        {
            ProductName = request.ProductName,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };

        // 2. Add entity to DbContext
        _context.Products.Add(product);

        // 3. Save changes to SQL Server
        await _context.SaveChangesAsync();

        // 4. Map Product entity to response DTO
        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedDate = product.CreatedDate
        };
    }

    public async Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request)
    {
        // 1. Find existing product
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == id);

        // 2. Handle product not found
        if (product is null)
        {
            return null;
        }

        // 3. Update editable properties
        product.ProductName = request.ProductName;
        product.Description = request.Description;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;

        // 4. Save changes
        await _context.SaveChangesAsync();

        // 5. Return updated product
        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            CreatedDate = product.CreatedDate
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        // 1. Find product
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == id);

        // 2. Handle product not found
        if (product is null)
        {
            return false;
        }

        // 3. Mark entity for deletion
        _context.Products.Remove(product);

        // 4. Save changes
        await _context.SaveChangesAsync();

        return true;
    }
}