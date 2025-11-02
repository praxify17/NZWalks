using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
	public interface IWalkRepository
	{
		Task<Walk> CreateAsync(Walk walk);
		Task<Walk> UpdateAsync(Guid id, Walk walk);
		Task<Walk?> GetByIdAsync(Guid id);
		Task<List<Walk>> GetAllAsync(string? filterOn = null, string? filterQuery = null,
			string? sortBy = null, bool isAscending = true, int pageNumber = 1, int pageSize = 1000);
		Task<Walk?> DeleteAsync(Guid id);
	}
}
