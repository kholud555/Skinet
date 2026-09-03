using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ProductRespository(StoreContext context) : IProductRepository
    {
        public void AddProduct(Product product) => context.Products.Add(product);
      
        public async Task<IReadOnlyList<Product>> GetProductsAsync (string? brand , string? type , string? search , string? sort)
        {
            var query = context.Products.AsNoTracking().AsQueryable();

            if(! string.IsNullOrWhiteSpace(brand)){
                query = query.Where(p => p.Brand == brand);
            }

            if(! string.IsNullOrWhiteSpace(type)){
                query = query.Where(p => p.Type == type);
            }

            if(! string.IsNullOrWhiteSpace(search)){
                query = query.Where(p => p.Name.Contains(search));
            }

            query = sort switch
            {
                "priceAsc" => query.OrderBy(q => q.Price),
                "pricceDesc" => query.OrderByDescending(q => q.Price),
                _ => query.OrderBy(q => q.Name)
            };

            return await query.ToListAsync();
        }
        public void DeleteProduct(Product product) => context.Products.Remove(product);
        

        public async Task<IReadOnlyList<Product>> GetAllAsync() => await context.Products.ToListAsync();

        public async Task<IReadOnlyList<string?>> GetBrandsAsync() 
            =>  await context.Products.Select(p => p.Brand).Distinct().ToListAsync();
       

        public async Task<Product?> GetProductByIdAsync(int id) => await context.Products.FindAsync(id);

        public async Task<IReadOnlyList<string?>> GetTypesAsync()
        => await context.Products.Select(p => p.Type).Distinct().ToListAsync();

        public bool ProductExists(int id)=> context.Products.Any(p => p.Id == id);
       

        public async Task<bool> SaveChangeAsync() => await context.SaveChangesAsync() > 0;
      
        public void UpdateProduct(Product product) => context.Entry(product).State = EntityState.Modified;

    }
}
