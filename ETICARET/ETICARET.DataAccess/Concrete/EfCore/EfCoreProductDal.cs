using ETICARET.DataAccess.Abstract;
using ETICARET.Entities;
using ETICARET.Entities.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ETICARET.DataAccess.Concrete.EfCore
{
    public class EfCoreProductDal(EticaretContext context) : EfCoreGenericRepository<Product>(context), IProductDal
    {
        private IQueryable<Product> ListQuery() => Table.AsNoTracking().Include(p => p.Images.OrderBy(i => i.Id).Take(1));
        public async Task<List<Product>> GetAllForAdminAsync()
       => await ListQuery()
            .Include(p => p.Categories).AsSplitQuery().OrderByDescending(p => p.Id).ToListAsync();

        public async Task<Product?> GetDetailsAsync(int id)
       => await Table
            .Include(p => p.Images).Include(p => p.Categories).AsSplitQuery().FirstOrDefaultAsync(p => p.Id == id);

        public async Task<List<Product>> GetHomeProductsAsync(int count)
       => await ListQuery().Where(p => p.IsHome && p.Stock > 0).Take(count).ToListAsync();

        public async Task<List<Product>> GetLatestAsync(int count)
       => await ListQuery().OrderByDescending(p => p.Id).Take(count).ToListAsync();

        public async Task<List<Product>> GetLowStockAsync(int threshold)
        => await Table.AsNoTracking().Where(p => p.Stock <= threshold).OrderBy(p => p.Stock).ToListAsync();

        public async Task<PagedResult<Product>> GetPagedAsync(ProductFilter productFilter)
        {
            var query = ListQuery();
            if (!string.IsNullOrWhiteSpace(productFilter.Category))
                 query = query.Where(p => p.Categories.Any(c => c.Name == productFilter.Category));
            if (!string.IsNullOrWhiteSpace(productFilter.Search))
                query = query.Where(p => p.Name.Contains(productFilter.Search) 
                || (p.Description != null && p.Description.Contains(productFilter.Search)));
            query = productFilter.Sort switch
            {
                ProductSort.PriceAsc => query.OrderBy(p => p.Price),
                ProductSort.PriceDesc => query.OrderByDescending(p => p.Price),
                ProductSort.Newest => query.OrderByDescending(p => p.Id),
                _ => query.OrderByDescending(p => p.Stock > 0).ThenByDescending(p => p.IsHome).ThenBy(p => p.Id)
            };
            var totalCount = await query.CountAsync();

            var items = await query.Skip((productFilter.Page - 1) * productFilter.PageSize)
                .Take(productFilter.PageSize).ToListAsync();
            return new PagedResult<Product>(items, totalCount);
        }

        public async Task<List<Product>> GetRelatedAsync(int productId, int count)
        {
            var categoryIds = Context.Products.Where(p => p.Id == productId)
                .SelectMany(p => p.Categories.Select(c => c.Id));
            return await ListQuery()
                .Where(p => p.Id != productId && p.Stock > 0 && p.Categories
                .Any(c => categoryIds.Contains(c.Id))).OrderByDescending(p => p.IsHome)
                .Take(count).ToListAsync();
        }


        public async Task<bool> HasOrdersAsync(int productId)
       => await Context.OrderItems.AnyAsync(i => i.ProductId == productId);
    }
}
