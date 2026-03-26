using Inventory.Api.Application;
using Inventory.Api.Controllers;
using Inventory.Api.Domain;
using Inventory.Api.Infrastructure;
using Inventory.Api.Validation;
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
                new ProductCreateDto("Test2", "SKU-001", null, 20, 3, 1),
                new ProductCreateValidator());

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task CreateProduct_Succeeds_Returns201()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);

            context.Categories.Add(new Category { Id = 1, Name = "TestCat" });
            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var result = await controller.Create(
                new ProductCreateDto("Test", "SKU-100", null, 10, 5, 1),
                new ProductCreateValidator());

            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task CreateProduct_InvalidPrice_ReturnsBadRequest()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);

            var controller = new ProductsController(context);

            var result = await controller.Create(
                new ProductCreateDto("Test", "SKU-101", null, -10, 5, 1),
                new ProductCreateValidator());

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task UpdateProduct_NonExisting_Returns404()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);

            var controller = new ProductsController(context);

            var result = await controller.Update(999,
                new ProductCreateDto("Test", "SKU-200", null, 10, 5, 1));

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateProduct_DuplicateSKU_ReturnsConflict()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);

            context.Products.AddRange(
                new Product { Id = 1, Name = "A", SKU = "SKU-1", Price = 10, Stock = 5, CategoryId = 1 },
                new Product { Id = 2, Name = "B", SKU = "SKU-2", Price = 10, Stock = 5, CategoryId = 1 }
            );

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var result = await controller.Update(2,
                new ProductCreateDto("B", "SKU-1", null, 10, 5, 1));

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task DeleteProduct_Succeeds_Returns204()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);

            context.Products.Add(new Product
            {
                Id = 1,
                Name = "Test",
                SKU = "SKU-300",
                Price = 10,
                Stock = 5,
                CategoryId = 1
            });

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteProduct_NotFound_Returns404()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);

            var controller = new ProductsController(context);

            var result = await controller.Delete(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetById_NotFound_Returns404()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);

            var controller = new ProductsController(context);

            var result = await controller.GetById(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetById_Success_ReturnsOk()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new InventoryDbContext(options);
            
            context.Categories.Add(new Category
            {
                Id = 1,
                Name = "Test Category"
            });

            context.Products.Add(new Product
            {
                Id = 1,
                Name = "Test",
                SKU = "SKU-400",
                Price = 10,
                Stock = 5,
                CategoryId = 1
            });

            await context.SaveChangesAsync();

            var controller = new ProductsController(context);

            var result = await controller.GetById(1);

            Assert.IsType<OkObjectResult>(result);
        }
    }
}
