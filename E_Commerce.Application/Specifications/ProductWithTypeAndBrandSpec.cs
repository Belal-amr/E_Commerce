using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    public class ProductWithTypeAndBrandSpec : BaseSpecification<Product, int>
    {
        //Get All
        //BrandId is not null => p => p.BrandId == BrandId
        //TypeId is not null => p => p.TypeId == TypeId
        //BrandId & TypeId is not null => p => p.BrandId == BrandId && p.TypeId == TypeId
        public ProductWithTypeAndBrandSpec(ProductQueryParams queryParams) 
            :base(p=>(!queryParams.BrandId.HasValue || queryParams.BrandId.Value == p.BrandId) 
            && (!queryParams.TypeId.HasValue || queryParams.TypeId.Value == p.TypeId)
            && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower())))
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
            switch (queryParams.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Id);
                    break;
            }

            ApplyPagination(queryParams.pageSize, queryParams.PageIndex);


        }
        public ProductWithTypeAndBrandSpec(int id ):base(x=> x.Id == id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
    }
}
