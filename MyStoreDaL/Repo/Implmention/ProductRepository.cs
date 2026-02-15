using Microsoft.EntityFrameworkCore;
using MyStoreDaL.Entites.Proudcts;
using MyStoreDaL.Helper;
using MyStoreDaL.Repo.Abstraction;

namespace MyStoreDaL.Repo.Implmention
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pagination<Product>> GetAllAsync(int pageIndex, int pageSize, string sort = null, string brands = null , string types = null)
        {

            var query = _context.Products.Include(p => p.ProductBrand)
                .Include(p => p.ProductType).AsQueryable();



            // FILTER BY STRING
            if (!string.IsNullOrEmpty(brands))
            {
                var brandList = brands.Split(',').Select(b => b.Trim()).ToList();
                query = query.Where(p => brandList.Contains(p.ProductBrand.Name));
            }

            if (!string.IsNullOrEmpty(types))
            {
                var typeList = types.Split(',').Select(t => t.Trim()).ToList();
                query = query.Where(p => typeList.Contains(p.ProductType.Name));
            }


            // SORT
            query = sort switch
                {
                    "name" => query.OrderBy(p => p.Name),
                    "priceAsc" => query.OrderBy(p => p.Price),
                    "priceDesc" => query.OrderByDescending(p => p.Price),
                    _ => query.OrderBy(p => p.Id)
                };

                var count = await query.CountAsync();

            var data = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new Pagination<Product>
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                Count = count,
                Data = data
            };
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<List<string>> GetBrandsAsync()
        {
            return await _context.ProductBrands
                .Select(b => b.Name)
                .Distinct()
                .ToListAsync();
        }

        public async Task<List<string>> GetTypesAsync()
        {
            return await _context.ProductTypes
                .Select(t => t.Name)
                .Distinct()
                .ToListAsync();
        }
    }
}
