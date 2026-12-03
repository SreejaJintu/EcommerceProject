using ClothingCommerce.Api.DTOs.Brands;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClothingCommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandsController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandsController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var brands = await _brandService.GetAllAsync();
        return Ok(brands);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var brand = await _brandService.GetByIdAsync(id);

        if (brand == null)
            return NotFound(new { message = "Brand not found." });

        return Ok(brand);
    }

    [HttpPost]
    public async Task<IActionResult> Create(BrandCreateDto dto)
    {
        var brand = await _brandService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = brand.BrandId },
            brand);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BrandUpdateDto dto)
    {
        var updated = await _brandService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new { message = "Brand not found." });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _brandService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Brand not found." });

        return NoContent();
    }
}
