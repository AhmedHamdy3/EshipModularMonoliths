using Basket.Data.JsonConverters;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Basket.Data.Repository
{
    public class CachedBasketRepository(IBasketRepository basketRepository, IDistributedCache cache)
        : IBasketRepository
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new ShoppingCartConverter(), new ShoppingCartItemConverter() }
        };
        public async Task<ShoppingCart> GetBasket(string userName, bool asNoTracking = true, CancellationToken cancellationToken = default)
        {
            if (!asNoTracking)
            {
                return await basketRepository.GetBasket(userName, asNoTracking, cancellationToken);
            }
            var cacheBasket = await cache.GetStringAsync(userName, cancellationToken);
            if (!string.IsNullOrEmpty(cacheBasket))
            {
                return JsonSerializer.Deserialize<ShoppingCart>(cacheBasket, _options)!;
            }
            var basket = await basketRepository.GetBasket(userName, asNoTracking, cancellationToken);
            await cache.SetStringAsync(userName, JsonSerializer.Serialize(basket, _options), cancellationToken);
            return basket;
        }
        public async Task<ShoppingCart> CreateBasket(ShoppingCart shoppingCart, CancellationToken cancellationToken = default)
        {
            await basketRepository.CreateBasket(shoppingCart, cancellationToken);
            await cache.SetStringAsync(shoppingCart.UserName, JsonSerializer.Serialize(shoppingCart, _options));
            return shoppingCart;
        }

        public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
        {
            await basketRepository.DeleteBasket(userName, cancellationToken);
            await cache.RemoveAsync(userName, cancellationToken);
            return true;
        }


        public async Task<int> SaveChangesAsync(string? userName,CancellationToken cancellationToken = default)
        {
            var result = await basketRepository.SaveChangesAsync(userName, cancellationToken);
            if(userName is not null)
            {
                await cache.RemoveAsync(userName, cancellationToken);
            }
            return result;
        }
    }
}
