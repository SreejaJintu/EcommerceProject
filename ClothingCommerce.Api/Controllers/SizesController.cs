using ClothingCommerce.Api.DTOs.Sizes;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClothingCommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SizesController : ControllerBase
{
    private readonly ISizeService _sizeService;

    public SizesController(ISizeService sizeService)
    {
        _sizeService = sizeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sizes = await _sizeService.GetAllAsync();
        return Ok(sizes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var size = await _sizeService.GetByIdAsync(id);

        if (size == null)
            return NotFound(new { message = "Size not found." });

        return Ok(size);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SizeCreateDto dto)
    {
        var size = await _sizeService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = size.SizeId },
            size);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SizeUpdateDto dto)
    {
        var updated = await _sizeService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new { message = "Size not found." });

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _sizeService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Size not found." });

        return NoContent();
    }
}
