using ClothingCommerce.Api.DTOs.Cart;
using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface ICartRepository
{
    Task<CartResponseDto> GetCartAsync(int customerId);

    Task<ProductVariant?> GetProductVariantAsync(int productVariantId);

    Task AddOrUpdateItemAsync(int customerId, int productVariantId, int quantity);

    Task<bool> UpdateItemQuantityAsync(int customerId, int cartItemId, int quantity);

    Task<bool> RemoveItemAsync(int customerId, int cartItemId);
}
