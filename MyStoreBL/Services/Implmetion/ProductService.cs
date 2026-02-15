using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites.Proudcts;
using MyStoreDaL.Helper;
using MyStoreDaL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyStoreBL.Services.Implmetion
{

    
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }
        public async Task<Pagination<Product>> GetAllProductsAsync(int pageIndex, int pageSize, string sort = null, string brands =null  , string types=null)
        {
            return await _repo.GetAllAsync(pageIndex, pageSize, sort,brands ,types);
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }
        public async Task<List<string>> GetBrandsAsync()
        {
            return await _repo.GetBrandsAsync();
        }

        public async Task<List<string>> GetTypesAsync()
        {
            return await _repo.GetTypesAsync();
        }
    }
}
