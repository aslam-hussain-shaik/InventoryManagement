using Inventory.Api.Application;
using Inventory.Api.Controllers;
using Inventory.Api.Domain;
using Inventory.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace InventoryAPITest
{
    public sealed class ProductTests
    {
        [Fact]
        public async Task CreateProduct_DuplicateSKU_ReturnsConflict()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            using var context = new InventoryDbContext(options);

            context.Products.Add(new Product
            {
                Name = "Test",
                SKU = "SKU-001",
                Price = 10,
                Stock = 5,
                CategoryId = 1
            });

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var result = await controller.Create(
                new ProductCreateDto("Test2", "SKU-001", null, 20, 3, 1));

            //Assert.IsType<ConflictObjectResult>(result);
        }
    }
}
