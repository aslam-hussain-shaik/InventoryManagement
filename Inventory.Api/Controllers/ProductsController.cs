using FluentValidation;
using Inventory.Api.Application;
using Inventory.Api.Domain;
using Inventory.Api.Infrastructure;
using Inventory.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Dynamic;

namespace Inventory.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public ProductsController(InventoryDbContext context)
        {
            _context = context;
        }

        /// <summary>Create a product </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(ProductCreateDto dto, IValidator<ProductCreateDto> validator)
        {
            var validationResult =  await validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            if (await _context.Products.AnyAsync(p => p.SKU == dto.SKU))
                return Conflict(new { message = "Duplicate SKU" });

            var product = new Product
            {
                Name = dto.Name,
                SKU = dto.SKU,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                CategoryId = dto.CategoryId,
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var response = await _context.Products
                .Where(p => p.Id == product.Id)
                .Select(p => new ProductResponseDto(
                    p.Id,
                    p.Name,
                    p.SKU,
                    p.Description,
                    p.Price,
                    p.Stock,
                    p.CategoryId,
                    p.Category.Name
                ))
                .FirstAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = response.Id },
                response);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductResponseDto(
                    p.Id,
                    p.Name,
                    p.SKU,
                    p.Description,
                    p.Price,
                    p.Stock,
                    p.CategoryId,
                    p.Category.Name
                ))
                .FirstOrDefaultAsync();

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize > 100) pageSize = 100;

            var query = _context.Products.AsQueryable();

            var total = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductResponseDto(
                    p.Id,
                    p.Name,
                    p.SKU,
                    p.Description,
                    p.Price,
                    p.Stock,
                    p.CategoryId,
                    p.Category.Name
                ))
                .ToListAsync();

            return Ok(new PagedResult<ProductResponseDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = total
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductCreateDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            if (await _context.Products
                .AnyAsync(p => p.SKU == dto.SKU && p.Id != id))
                return Conflict(new { message = "Duplicate SKU" });

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExists)
                return BadRequest(new { message = "Invalid CategoryId" });

            product.Name = dto.Name;
            product.SKU = dto.SKU;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.CategoryId = dto.CategoryId;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var response = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductResponseDto(
                    p.Id,
                    p.Name,
                    p.SKU,
                    p.Description,
                    p.Price,
                    p.Stock,
                    p.CategoryId,
                    p.Category.Name
                ))
                .FirstAsync();

            return Ok(response);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
