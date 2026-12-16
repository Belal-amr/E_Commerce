using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int durationInSec;

        public RedisCacheAttribute(int durationInSec = 60)
        {
            this.durationInSec = durationInSec;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Service from Container (DI)
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            var  data = await cacheService.GetDataAsync(cacheKey);

            //If Data Exists In Cache => Take It + Skip Endpoint
            if (!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            //If Data Not Exists In Cache => Execute Endpoint + Store Data In Cache If Result Is (200Ok)
            var executedContext = await next.Invoke();
            if(executedContext.Result is OkObjectResult { Value : not null} ok)
            {
                await cacheService.SetDataAsync(cacheKey, ok.Value , TimeSpan.FromSeconds(durationInSec));
            }
        }

        private string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);
            if (request.Query.Any())
            {
                key.Append("?");
                foreach (var (k,v) in request.Query.OrderBy(x=>x.Key))
                {
                    key.Append(k).Append("=").Append(v).Append("&");
                }
            }
            return key.ToString();
        }   
    }
}
