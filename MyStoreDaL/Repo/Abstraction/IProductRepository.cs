namespace MyStoreDaL.Repo.Abstraction
{
    public interface IProductRepository
    {
        Task<Pagination<Product>> GetAllAsync(int pageIndex, int pageSize, string sort = null, string brands = null ,string types = null);
        Task<Product> GetByIdAsync(int id);
        Task<List<string>> GetBrandsAsync();
        Task<List<string>> GetTypesAsync();
    }
}
