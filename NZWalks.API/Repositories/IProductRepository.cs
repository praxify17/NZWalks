
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
	public interface IProductRepository
	{
		Task<Product> CreateProductAsync(Product productDomainModel);
		Task<List<Product>> GetAllProductAsync();
		Task<Product> GetProductByIdAsync(Guid id);
	}
}
