using IdentityRestDemo.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id}/products")]
    public IActionResult GetProducts(int id)
    {
        var products = _context.Products
            .Where(p => p.CategoryId == id)
            .ToList();

        return Ok(products);
    }
}
