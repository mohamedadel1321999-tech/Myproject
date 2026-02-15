using MyStoreDaL.Entites.Proudcts;
using MyStoreDaL.Helper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyStoreBL.Services.Abstraction
{
    public interface IProductService
    {
        Task<Pagination<Product>> GetAllProductsAsync(int pageIndex, int pageSize, string sort = null,string brand = null , string type = null);
        Task<Product> GetProductByIdAsync(int id);
        Task<List<string>> GetBrandsAsync();
        Task<List<string>> GetTypesAsync();
    }
}
