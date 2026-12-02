using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService productService;

        public ProductsController(IProductService productService)
        {
            this.productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<Result<IReadOnlyList<ProductDto>>>>GetAllProducts([FromQuery]ProductQueryParams queryParams, CancellationToken ct)
        {
            var result = await productService.GetAllProductsAsync(queryParams, ct);
            return Ok(result);
        } 
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>>GetProduct(int id,CancellationToken ct)
        {
            var result = await productService.GetProductByIdAsync(id,ct);
            return Ok(result);
        }
        [HttpGet("types")]
        public async Task<ActionResult<Result<IReadOnlyList<TypeDto>>>> GetAllTypes(CancellationToken ct)
        {
            var result = await productService.GetAllTypesAsync(ct);
            return Ok(result);
        }
        [HttpGet("brands")]
        public async Task<ActionResult<Result<IReadOnlyList<BrandDto>>>> GetAllBrands(CancellationToken ct)
        {
            var result = await productService.GetAllBrandsAsync(ct);
            return Ok(result);
        }
    }
}
