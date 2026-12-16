using E_Commerce.API.Attributes;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class ProductsController : APIBaseController
    {
        private readonly IProductService productService;

        public ProductsController(IProductService productService)
        {
            this.productService = productService;
        }
        [HttpGet]
        [RedisCache(90)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>>GetAllProducts([FromQuery]ProductQueryParams queryParams, CancellationToken ct)
        {
            var result = await productService.GetAllProductsAsync(queryParams, ct);
            return ToActionResult(result);
        } 
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>>GetProduct(int id,CancellationToken ct)
        {
            var result = await productService.GetProductByIdAsync(id,ct);
            return ToActionResult(result);
        }
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var result = await productService.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            var result = await productService.GetAllBrandsAsync(ct);
            return ToActionResult(result);
        }
    }
}
