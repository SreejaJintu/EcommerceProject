using ClothingCommerce.Api.DTOs.Addresses;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class CustomerAddressService : ICustomerAddressService
{
    private readonly ICustomerAddressRepository _repository;

    private static readonly HashSet<string> AllowedAddressTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Home", "Office", "Other"
        };

    public CustomerAddressService(ICustomerAddressRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AddressResponseDto>> GetAllAsync(int customerId)
    {
        var addresses = await _repository.GetAllByCustomerIdAsync(customerId);

        return addresses.Select(MapToResponse);
    }

    public async Task<AddressResponseDto> GetByIdAsync(int addressId, int customerId)
    {
        var address = await GetOwnedAddressAsync(addressId, customerId);

        return MapToResponse(address);
    }

    public async Task<AddressResponseDto> CreateAsync(
        int customerId, AddressCreateDto dto)
    {
        ValidateAddressType(dto.AddressType);

        var existingAddresses =
            (await _repository.GetAllByCustomerIdAsync(customerId)).ToList();

        bool makeDefault = dto.IsDefault || existingAddresses.Count == 0;

        if (makeDefault)
        {
            foreach (var existing in existingAddresses)
                existing.IsDefault = false;
        }

        var address = new CustomerAddress
        {
            CustomerId = customerId,
            AddressType = NormalizeAddressType(dto.AddressType),
            FullName = dto.FullName.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            AddressLine1 = dto.AddressLine1.Trim(),
            AddressLine2 = dto.AddressLine2?.Trim(),
            City = dto.City.Trim(),
            State = dto.State.Trim(),
            PostalCode = dto.PostalCode.Trim(),
            Country = dto.Country.Trim(),
            IsDefault = makeDefault,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(address);
        await _repository.SaveChangesAsync();

        return MapToResponse(address);
    }

    public async Task UpdateAsync(
        int addressId, int customerId, AddressUpdateDto dto)
    {
        ValidateAddressType(dto.AddressType);

        var address = await GetOwnedAddressAsync(addressId, customerId);

        address.AddressType = NormalizeAddressType(dto.AddressType);
        address.FullName = dto.FullName.Trim();
        address.PhoneNumber = dto.PhoneNumber.Trim();
        address.AddressLine1 = dto.AddressLine1.Trim();
        address.AddressLine2 = dto.AddressLine2?.Trim();
        address.City = dto.City.Trim();
        address.State = dto.State.Trim();
        address.PostalCode = dto.PostalCode.Trim();
        address.Country = dto.Country.Trim();

        await _repository.SaveChangesAsync();
    }

    public async Task SetDefaultAsync(int addressId, int customerId)
    {
        var address = await GetOwnedAddressAsync(addressId, customerId);

        var addresses =
            await _repository.GetAllByCustomerIdAsync(customerId);

        foreach (var item in addresses)
            item.IsDefault = item.AddressId == addressId;

        await _repository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int addressId, int customerId)
    {
        var address = await GetOwnedAddressAsync(addressId, customerId);

        var wasDefault = address.IsDefault;

        var addresses =
            (await _repository.GetAllByCustomerIdAsync(customerId)).ToList();

        _repository.Delete(address);

        if (wasDefault)
        {
            var nextDefault = addresses
                .Where(a => a.AddressId != addressId)
                .OrderBy(a => a.CreatedAt)
                .FirstOrDefault();

            if (nextDefault != null)
                nextDefault.IsDefault = true;
        }

        await _repository.SaveChangesAsync();
    }

    private async Task<CustomerAddress> GetOwnedAddressAsync(
        int addressId, int customerId)
    {
        var address = await _repository.GetByIdAsync(addressId, customerId);

        if (address == null)
            throw new NotFoundException("Address not found.");

        return address;
    }

    private static void ValidateAddressType(string addressType)
    {
        if (!AllowedAddressTypes.Contains(addressType.Trim()))
            throw new BadRequestException(
                "Address type must be Home, Office or Other.");
    }

    private static string NormalizeAddressType(string addressType)
    {
        var value = addressType.Trim();

        return char.ToUpperInvariant(value[0]) +
               value.Substring(1).ToLowerInvariant();
    }

    private static AddressResponseDto MapToResponse(CustomerAddress address)
    {
        return new AddressResponseDto
        {
            AddressId = address.AddressId,
            AddressType = address.AddressType,
            FullName = address.FullName,
            PhoneNumber = address.PhoneNumber,
            AddressLine1 = address.AddressLine1,
            AddressLine2 = address.AddressLine2,
            City = address.City,
            State = address.State,
            PostalCode = address.PostalCode,
            Country = address.Country,
            IsDefault = address.IsDefault,
            CreatedAt = address.CreatedAt
        };
    }
}
