using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.DTOs.Cart;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class CartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;

    public CartRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Get the customer's cart and convert it into a response DTO
    public async Task<CartResponseDto> GetCartAsync(int customerId)
    {
        var cart = await _context.Carts
            .AsNoTracking()
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(v => v.Product)
                        .ThenInclude(p => p.ProductImages)
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(v => v.Size)
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(v => v.Color)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (cart == null)
        {
            return new CartResponseDto();
        }

        var response = new CartResponseDto
        {
            CartId = cart.CartId,

            Items = cart.CartItems.Select(ci => new CartItemResponseDto
            {
                CartItemId = ci.CartItemId,
                ProductVariantId = ci.ProductVariantId,
                ProductName = ci.ProductVariant.Product.ProductName,
                SKU = ci.ProductVariant.SKU,
                SizeName = ci.ProductVariant.Size != null
                    ? ci.ProductVariant.Size.SizeName
                    : null,
                ColorName = ci.ProductVariant.Color != null
                    ? ci.ProductVariant.Color.ColorName
                    : null,
                ImageUrl = ci.ProductVariant.Product.ProductImages
                    .Where(i => i.IsPrimary)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
                    ?? ci.ProductVariant.Product.ProductImages
                        .OrderBy(i => i.DisplayOrder)
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault(),
                UnitPrice = ci.ProductVariant.Price,
                Quantity = ci.Quantity,
                TotalPrice = ci.ProductVariant.Price * ci.Quantity
            }).ToList()
        };

        response.TotalItems = response.Items.Sum(i => i.Quantity);
        response.Subtotal = response.Items.Sum(i => i.TotalPrice);

        return response;
    }

    // Retrieve an active product variant
    public async Task<ProductVariant?> GetProductVariantAsync(int productVariantId)
    {
        return await _context.ProductVariants
            .Include(v => v.Product)
            .Include(v => v.Size)
            .Include(v => v.Color)
            .FirstOrDefaultAsync(v =>
                v.ProductVariantId == productVariantId &&
                v.IsActive &&
                v.Product.IsActive);
    }

    // Create a cart if necessary, then add or increase the variant quantity
    public async Task AddOrUpdateItemAsync(
        int customerId,
        int productVariantId,
        int quantity)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (cart == null)
        {
            cart = new Cart
            {
                CustomerId = customerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Carts.AddAsync(cart);
        }

        var existingItem = cart.CartItems
            .FirstOrDefault(ci => ci.ProductVariantId == productVariantId);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            var cartItem = new CartItem
            {
                ProductVariantId = productVariantId,
                Quantity = quantity,
                AddedAt = DateTime.UtcNow
            };

            cart.CartItems.Add(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    // Update the quantity of an existing cart item
    public async Task<bool> UpdateItemQuantityAsync(
        int customerId,
        int cartItemId,
        int quantity)
    {
        var cartItem = await _context.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci =>
                ci.CartItemId == cartItemId &&
                ci.Cart.CustomerId == customerId);

        if (cartItem == null)
            return false;

        cartItem.Quantity = quantity;
        cartItem.Cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // Remove an item belonging to the customer
    public async Task<bool> RemoveItemAsync(
        int customerId,
        int cartItemId)
    {
        var cartItem = await _context.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci =>
                ci.CartItemId == cartItemId &&
                ci.Cart.CustomerId == customerId);

        if (cartItem == null)
            return false;

        cartItem.Cart.UpdatedAt = DateTime.UtcNow;

        _context.CartItems.Remove(cartItem);

        await _context.SaveChangesAsync();

        return true;
    }
}
