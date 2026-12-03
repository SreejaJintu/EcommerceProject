using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClothingCommerce.Api.Configurations;
using ClothingCommerce.Api.DTOs.Auth;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ClothingCommerce.Api.Exceptions;

namespace ClothingCommerce.Api.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IPasswordHasher<Customer> _passwordHasher;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        ICustomerRepository customerRepository,
        IPasswordHasher<Customer> passwordHasher,
        IOptions<JwtSettings> jwtOptions)
    {
        _customerRepository = customerRepository;
        _passwordHasher = passwordHasher;
        _jwtSettings = jwtOptions.Value;
    }
public async Task<CustomerProfileDto> GetProfileAsync(int customerId)
{
    var customer = await _customerRepository.GetByIdAsync(customerId);

    if (customer == null || !customer.IsActive)
        throw new NotFoundException("Customer not found.");

    return new CustomerProfileDto
    {
        CustomerId = customer.CustomerId,
        FullName = customer.FullName,
        Email = customer.Email,
        PhoneNumber = customer.PhoneNumber,
        CreatedAt = customer.CreatedAt
    };
}
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        string email = dto.Email.Trim().ToLowerInvariant();

        var existingCustomer =
            await _customerRepository.GetByEmailAsync(email);

        if (existingCustomer != null)
            throw new ConflictException("Email is already registered.");

        var customer = new Customer
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PhoneNumber = dto.PhoneNumber.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        customer.PasswordHash =
            _passwordHasher.HashPassword(customer, dto.Password);

        await _customerRepository.AddAsync(customer);

        return new AuthResponseDto
        {
            CustomerId = customer.CustomerId,
            FullName = customer.FullName,
            Email = customer.Email,
            Token = GenerateToken(customer)
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        string email = dto.Email.Trim().ToLowerInvariant();

        var customer =
            await _customerRepository.GetByEmailAsync(email);

        if (customer == null || !customer.IsActive)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            customer,
            customer.PasswordHash,
            dto.Password
        );

        if (verificationResult == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            customer.PasswordHash =
                _passwordHasher.HashPassword(customer, dto.Password);

            // Persist the updated hash through the repository.
            // We'll add an update method to the repository next.
        }

        return new AuthResponseDto
        {
            CustomerId = customer.CustomerId,
            FullName = customer.FullName,
            Email = customer.Email,
            Token = GenerateToken(customer)
        };
    }

    private string GenerateToken(Customer customer)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, customer.CustomerId.ToString()),
            new Claim(ClaimTypes.Name, customer.FullName),
            new Claim(ClaimTypes.Email, customer.Email)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.Secret));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
