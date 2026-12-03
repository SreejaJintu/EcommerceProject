using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class CustomerAddressRepository : ICustomerAddressRepository
{
    private readonly ApplicationDbContext _context;

    public CustomerAddressRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CustomerAddress>> GetAllByCustomerIdAsync(int customerId)
    {
        return await _context.CustomerAddresses
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<CustomerAddress?> GetByIdAsync(int addressId, int customerId)
    {
        return await _context.CustomerAddresses
            .FirstOrDefaultAsync(a =>
                a.AddressId == addressId &&
                a.CustomerId == customerId);
    }

    public async Task AddAsync(CustomerAddress address)
    {
        await _context.CustomerAddresses.AddAsync(address);
    }

    public void Delete(CustomerAddress address)
    {
        _context.CustomerAddresses.Remove(address);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
