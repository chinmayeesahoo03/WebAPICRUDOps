using Microsoft.EntityFrameworkCore;
using WebAPICRUDOps.Data;
using WebAPICRUDOps.Models;
namespace WebAPICRUDOps.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        public ProductRepository(AppDbContext db) => _db = db;
        public Task<List<Product>> GetAllAsync() => _db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
        public Task<Product?> GetByIdAsync(int id) => _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        public async Task<Product> AddAsync(Product p)
        {
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
            return p;
        }
        public async Task<Product?> UpdateAsync(Product p)
        {
            if (!await _db.Products.AnyAsync(x => x.Id == p.Id)) return null;
            _db.Products.Update(p);
            await _db.SaveChangesAsync();
            return p;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var e = await _db.Products.FindAsync(id);
            if (e is null) return false;
            _db.Products.Remove(e);
            await _db.SaveChangesAsync();
            return true;
        }
        public Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            var q = _db.Products.Where(p => p.Name == name);
            if (excludeId.HasValue) q = q.Where(p => p.Id != excludeId.Value);
            return q.AnyAsync();
        }
    }
}
