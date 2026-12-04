using ClothingCommerce.Api.DTOs.Storefront;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClothingCommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StorefrontProductsController : ControllerBase
{
    private readonly IStorefrontProductService _service;

    public StorefrontProductsController(IStorefrontProductService service)
    {
        _service = service;
    }

    // GET: api/StorefrontProducts
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationRequestDto pagination)
    {
        var products = await _service.GetAllAsync(pagination);
        return Ok(products);
    }

    // GET: api/StorefrontProducts/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(product);
    }

    // GET: api/StorefrontProducts/category/2
    [HttpGet("category/{categoryId:int}")]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        var products = await _service.GetByCategoryAsync(categoryId);
        return Ok(products);
    }

    // GET: api/StorefrontProducts/filter
    [HttpGet("filter")]
    public async Task<IActionResult> Filter(
        [FromQuery] StorefrontProductFilterDto filter)
    {
        var products = await _service.FilterAsync(filter);
        return Ok(products);
    }

    // GET: api/StorefrontProducts/search?keyword=linen
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string keyword,
        [FromQuery] PaginationRequestDto pagination)
    {
        var products = await _service.SearchAsync(keyword, pagination);
        return Ok(products);
    }
}
