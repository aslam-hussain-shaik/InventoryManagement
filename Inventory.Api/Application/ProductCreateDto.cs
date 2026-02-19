namespace Inventory.Api.Application
{
    public record ProductCreateDto (
        string Name,
        string SKU,
        string? Description,
        decimal Price,
        int Stock,
        int CategoryId
    );
}
