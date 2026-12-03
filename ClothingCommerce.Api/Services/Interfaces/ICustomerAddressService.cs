using ClothingCommerce.Api.DTOs.Addresses;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface ICustomerAddressService
{
    Task<IEnumerable<AddressResponseDto>> GetAllAsync(int customerId);

    Task<AddressResponseDto> GetByIdAsync(int addressId, int customerId);

    Task<AddressResponseDto> CreateAsync(int customerId, AddressCreateDto dto);

    Task UpdateAsync(int addressId, int customerId, AddressUpdateDto dto);

    Task DeleteAsync(int addressId, int customerId);

    Task SetDefaultAsync(int addressId, int customerId);
}
