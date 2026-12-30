namespace ProductManagement.Api.DTOs;

public class ProductResponse
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public DateTimeOffset CreatedDate { get; set; }
}