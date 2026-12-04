using ClothingCommerce.Api.DTOs.Cart;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int customerId);

    Task<CartResponseDto> AddToCartAsync(int customerId, AddToCartDto dto);

    Task<CartResponseDto?> UpdateItemQuantityAsync(
        int customerId,
        int cartItemId,
        UpdateCartItemDto dto);

    Task<bool> RemoveItemAsync(int customerId, int cartItemId);
}
