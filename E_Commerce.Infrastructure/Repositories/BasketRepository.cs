using E_Commerce.Domain.Contract;
using E_Commerce.Domain.Entities.Baskets;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;
        public BasketRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TimeToLive = default, CancellationToken ct = default)
        {
            string value = JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(basket.Id, value, TimeToLive ?? TimeSpan.FromDays(7));
            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            return await _database.KeyDeleteAsync(basketId);
        }

        public async Task<CustomerBasket?> GetBasketAsync(string Id, CancellationToken ct = default)
        {
            var basket = await _database.StringGetAsync(Id);
            return basket.HasValue ? JsonSerializer.Deserialize<CustomerBasket>(basket!) : null;
        }
    }
}
