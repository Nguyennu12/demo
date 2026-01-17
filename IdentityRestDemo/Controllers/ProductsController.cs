using IdentityRestDemo.Data;
using IdentityRestDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // URL Query + Querying Data
    [HttpGet]
    public IActionResult Get(
        string? search,
        decimal? minPrice,
        string? sort,
        int page = 1,
        int pageSize = 5)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(p => p.Name.Contains(search));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice);

        if (sort == "price_desc")
            query = query.OrderByDescending(p => p.Price);

        var result = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(result);
    }

    // Data Modification
    [Authorize]
    [HttpPost]
    public IActionResult Create(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
        return Ok(product);
    }

    // Batch
    [Authorize]
    [HttpPost("batch")]
    public IActionResult CreateBatch(List<Product> products)
    {
        _context.Products.AddRange(products);
        _context.SaveChanges();
        return Ok(products);
    }
}
