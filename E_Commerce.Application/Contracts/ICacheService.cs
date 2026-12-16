using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDataAsync(string cachekey);
        Task SetDataAsync(string cachekey, object cacheValue, TimeSpan? ttl = null );
    }
}
