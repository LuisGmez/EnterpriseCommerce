using Microsoft.EntityFrameworkCore;
using Product.Domain.Entities;
using Product.Domain.Interfaces;
using Product.Domain.Models;

namespace Product.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepository(ProductDbContext context)
        {
            _context = context;
        }

        public async Task Add(ProductEntity product)
        {
          await _context.Products.AddAsync(product);
          await _context.SaveChangesAsync();
        }

        public async Task<ProductEntity?> GetById(Guid id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<PagedData<ProductEntity>> GetAll(
            ProductQueryCriteria criteria)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(criteria.Search))
            {
                query = query.Where(p => p.Name.Contains(criteria.Search));
            }

            if (criteria.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= criteria.MinPrice.Value);
            }

            if (criteria.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= criteria.MaxPrice.Value);
            }

            var totalCount = await query.CountAsync();

            bool descending =
                criteria.SortDirection?.ToLower() == "desc";

            query = criteria.SortBy?.ToLower() switch
            {
                "name" => descending
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name),

                "price" => descending
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),

                _ => query.OrderBy(p => p.Name)
            };



            var items = await query
                .Skip((criteria.Page - 1) * criteria.PageSize)
                .Take(criteria.PageSize)
                .ToListAsync();


            return new PagedData<ProductEntity>
            {
                Items = items,
                TotalCount = totalCount,
            };
        }

        public async Task Delete(ProductEntity product)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task Update(ProductEntity product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }
    }
}
