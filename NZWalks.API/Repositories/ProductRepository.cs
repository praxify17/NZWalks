using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
	public class ProductRepository : IProductRepository
	{
		private readonly ProductDbContext productDbContext;

		public ProductRepository(ProductDbContext productDbContext)
		{
			this.productDbContext = productDbContext;
		}
		public async Task<Product> CreateProductAsync(Product productDomainModel)
		{
			await productDbContext.Product.AddAsync(productDomainModel);
			await productDbContext.SaveChangesAsync();
			return productDomainModel;
		}

		public async Task<List<Product>> GetAllProductAsync()
		{
			return await productDbContext.Product.ToListAsync();
		}

		public async Task<Product> GetProductByIdAsync(Guid id)
		{
			var product = await productDbContext.Product.FirstOrDefaultAsync(x => x.IdGuid == id);
			if (product == null)
			{
				throw new InvalidOperationException($"Product with id '{id}' not found.");
			}
			return product;
		}
	}
}
