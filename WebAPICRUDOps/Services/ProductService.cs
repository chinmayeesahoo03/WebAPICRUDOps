using WebAPICRUDOps.Models;
using WebAPICRUDOps.Repositories;
namespace WebAPICRUDOps.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository r) => _repo = r;
        public Task<List<Product>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Product?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public async Task<Product> AddAsync(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name)) throw new ArgumentException();
            if (p.Price < 0) throw new ArgumentException();
            if (await _repo.ExistsByNameAsync(p.Name)) throw new InvalidOperationException();
            return await _repo.AddAsync(p);
        }
        public async Task<Product?> UpdateAsync(int id, Product p)
        {
            if (id != p.Id) throw new ArgumentException();
            if (await _repo.ExistsByNameAsync(p.Name, id)) throw new InvalidOperationException();
            return await _repo.UpdateAsync(p);
        }
        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
