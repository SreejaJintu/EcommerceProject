using System.Security.Claims;
using ClothingCommerce.Api.DTOs.Addresses;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClothingCommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomerAddressesController : ControllerBase
{
    private readonly ICustomerAddressService _service;

    public CustomerAddressesController(ICustomerAddressService service)
    {
        _service = service;
    }

    private int GetCustomerId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(value, out int customerId))
            throw new UnauthorizedAccessException("Invalid customer token.");

        return customerId;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync(GetCustomerId());
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id, GetCustomerId());
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AddressCreateDto dto)
    {
        var result = await _service.CreateAsync(GetCustomerId(), dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.AddressId },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AddressUpdateDto dto)
    {
        await _service.UpdateAsync(id, GetCustomerId(), dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id, GetCustomerId());
        return NoContent();
    }

    [HttpPatch("{id:int}/default")]
    public async Task<IActionResult> SetDefault(int id)
    {
        await _service.SetDefaultAsync(id, GetCustomerId());

        return Ok(new
        {
            success = true,
            message = "Default address updated successfully."
        });
    }
}
