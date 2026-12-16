using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class CacheService : ICacheService
    {
        private readonly ICacheRepository cacheRepository;

        public CacheService(ICacheRepository cacheRepository)
        {
            this.cacheRepository = cacheRepository;
        }
        public Task<string?> GetDataAsync(string cachekey)
        => cacheRepository.GetAsync(cachekey);

        public async Task SetDataAsync(string cachekey, object cacheValue, TimeSpan? ttl = null)
        {
            var jsonval = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            await cacheRepository.SetAsync(cachekey, jsonval, ttl);
        }
    }
}
