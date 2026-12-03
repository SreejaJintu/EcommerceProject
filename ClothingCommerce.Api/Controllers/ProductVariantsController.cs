using ClothingCommerce.Api.DTOs.ProductVariants;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClothingCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductVariantsController : ControllerBase
{
    private readonly IProductVariantService _service;

    public ProductVariantsController(IProductVariantService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Ok(await _service.GetByIdAsync(id));
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetByProductId(int productId)
    {
        return Ok(await _service.GetByProductIdAsync(productId));
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductVariantCreateDto dto)
    {
        var variant = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = variant.ProductVariantId },
            variant);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, ProductVariantUpdateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
