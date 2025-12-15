using Basket.API.DTOs;
using Basket.API.Models;
using MicroCommerce.BuildingBlocks.Exceptions;

namespace Basket.API.Services;

public class InMemoryBasketService
{
    private readonly Dictionary<string, ShoppingBasket> _baskets = new();
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<InMemoryBasketService> _logger;

    public InMemoryBasketService(
        IHttpClientFactory httpClientFactory,
        ILogger<InMemoryBasketService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<BasketDto> GetBasketAsync(string userId)
    {
        if (!_baskets.TryGetValue(userId, out var basket))
        {
            basket = new ShoppingBasket { UserId = userId };
            _baskets[userId] = basket;
        }

        return MapToDto(basket);
    }

    public async Task<BasketDto> AddItemAsync(string userId, AddBasketItemDto itemDto)
    {
        if (!_baskets.TryGetValue(userId, out var basket))
        {
            basket = new ShoppingBasket { UserId = userId };
            _baskets[userId] = basket;
        }

        var existingItem = basket.Items.FirstOrDefault(i => i.ProductId == itemDto.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += itemDto.Quantity;
        }
        else
        {
            basket.Items.Add(new BasketItem
            {
                ProductId = itemDto.ProductId,
                ProductName = itemDto.ProductName,
                UnitPrice = itemDto.UnitPrice,
                Quantity = itemDto.Quantity,
                PictureUrl = itemDto.PictureUrl
            });
        }

        return MapToDto(basket);
    }

    public async Task<BasketDto> UpdateItemAsync(string userId, UpdateBasketItemDto itemDto)
    {
        if (!_baskets.TryGetValue(userId, out var basket))
        {
            throw new NotFoundException("Basket", userId);
        }

        var item = basket.Items.FirstOrDefault(i => i.ProductId == itemDto.ProductId);
        if (item == null)
        {
            throw new NotFoundException("BasketItem", itemDto.ProductId);
        }

        if (itemDto.Quantity <= 0)
        {
            basket.Items.Remove(item);
        }
        else
        {
            item.Quantity = itemDto.Quantity;
        }

        return MapToDto(basket);
    }

    public async Task RemoveItemAsync(string userId, int productId)
    {
        if (!_baskets.TryGetValue(userId, out var basket))
        {
            throw new NotFoundException("Basket", userId);
        }

        var item = basket.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
        {
            throw new NotFoundException("BasketItem", productId);
        }

        basket.Items.Remove(item);
    }

    public async Task ClearBasketAsync(string userId)
    {
        if (_baskets.TryGetValue(userId, out var basket))
        {
            basket.Items.Clear();
        }
    }

    private static BasketDto MapToDto(ShoppingBasket basket)
    {
        return new BasketDto
        {
            UserId = basket.UserId,
            Items = basket.Items.Select(i => new BasketItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                PictureUrl = i.PictureUrl
            }).ToList(),
            Total = basket.Total
        };
    }
}

