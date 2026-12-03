using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface ICustomerAddressRepository
{
    Task<IEnumerable<CustomerAddress>> GetAllByCustomerIdAsync(int customerId);

    Task<CustomerAddress?> GetByIdAsync(int addressId, int customerId);

    Task AddAsync(CustomerAddress address);

    void Delete(CustomerAddress address);

    Task SaveChangesAsync();
}
