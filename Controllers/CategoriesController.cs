using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFCoreWebApp.Data;
using EFCoreWebApp.Models;

namespace EFCoreWebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetAll()
    {
        var categories = await _context.Categories
            .Select(c => new
            {
                c.Id,
                c.Name,
                ProductCount = c.Products.Count
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<object>> GetById(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return NotFound(new { message = $"Category with id {id} not found." });

        return Ok(new
        {
            category.Id,
            category.Name,
            Products = category.Products.Select(p => new
            {
                p.Id,
                p.Name,
                p.Price,
                p.Stock
            })
        });
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create([FromBody] CategoryCreateDto dto)
    {
        var exists = await _context.Categories.AnyAsync(c => c.Name == dto.Name);
        if (exists)
            return Conflict(new { message = $"Category '{dto.Name}' already exists." });

        var category = new Category { Name = dto.Name };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, new { category.Id, category.Name });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            return NotFound(new { message = $"Category with id {id} not found." });

        if (category.Products.Any())
            return Conflict(new { message = "Cannot delete category that has products." });

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
