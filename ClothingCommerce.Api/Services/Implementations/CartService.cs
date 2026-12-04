using ClothingCommerce.Api.DTOs.Cart;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class CartService : ICartService
{
    private readonly ICartRepository _repository;

    public CartService(ICartRepository repository)
    {
        _repository = repository;
    }

    // Get customer's cart
    public async Task<CartResponseDto> GetCartAsync(int customerId)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        return await _repository.GetCartAsync(customerId);
    }

    // Add product to cart
    public async Task<CartResponseDto> AddToCartAsync(
        int customerId,
        AddToCartDto dto)
    {
        if (customerId <= 0)
            throw new ArgumentException("Invalid customer ID.");

        if (dto.ProductVariantId <= 0)
            throw new ArgumentException("Invalid product variant.");

        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var variant = await _repository.GetProductVariantAsync(
            dto.ProductVariantId);

        if (variant == null)
            throw new InvalidOperationException(
                "Product variant is unavailable.");

        var cart = await _repository.GetCartAsync(customerId);

        var existingItem = cart.Items.FirstOrDefault(
            i => i.ProductVariantId == dto.ProductVariantId);

        int currentQuantity = existingItem?.Quantity ?? 0;
        int requestedTotal = currentQuantity + dto.Quantity;

        if (requestedTotal > variant.StockQuantity)
            throw new InvalidOperationException(
                $"Only {variant.StockQuantity} items are available in stock.");

        await _repository.AddOrUpdateItemAsync(
            customerId,
            dto.ProductVariantId,
            dto.Quantity);

        return await _repository.GetCartAsync(customerId);
    }

    // Update cart item quantity
    public async Task<CartResponseDto?> UpdateItemQuantityAsync(
        int customerId,
        int cartItemId,
        UpdateCartItemDto dto)
    {
        if (customerId <= 0 || cartItemId <= 0)
            throw new ArgumentException("Invalid customer or cart item ID.");

        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var cart = await _repository.GetCartAsync(customerId);

        var item = cart.Items.FirstOrDefault(
            i => i.CartItemId == cartItemId);

        if (item == null)
            return null;

        var variant = await _repository.GetProductVariantAsync(
            item.ProductVariantId);

        if (variant == null)
            throw new InvalidOperationException(
                "Product variant is no longer available.");

        if (dto.Quantity > variant.StockQuantity)
            throw new InvalidOperationException(
                $"Only {variant.StockQuantity} items are available in stock.");

        var updated = await _repository.UpdateItemQuantityAsync(
            customerId,
            cartItemId,
            dto.Quantity);

        if (!updated)
            return null;

        return await _repository.GetCartAsync(customerId);
    }

    // Remove cart item
    public async Task<bool> RemoveItemAsync(
        int customerId,
        int cartItemId)
    {
        if (customerId <= 0 || cartItemId <= 0)
            throw new ArgumentException("Invalid customer or cart item ID.");

        return await _repository.RemoveItemAsync(customerId, cartItemId);
    }
}
