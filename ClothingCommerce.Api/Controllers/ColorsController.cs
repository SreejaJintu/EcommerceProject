using ClothingCommerce.Api.DTOs.Colors;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClothingCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ColorsController : ControllerBase
{
    private readonly IColorService _service;

    public ColorsController(IColorService service)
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

    [HttpPost]
    public async Task<IActionResult> Create(ColorCreateDto dto)
    {
        var color = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = color.ColorId },
            color);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ColorUpdateDto dto)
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
