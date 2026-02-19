namespace Inventory.Api.Application
{
    public record ProductResponseDto (
        int Id,
        string Name,
        string SKU,
        string? Description,
        decimal Price,
        int Stock,
        int CategoryId,
        string CategoryName
    );
}
