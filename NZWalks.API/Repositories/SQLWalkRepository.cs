using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Repositories
{
	public class SQLWalkRepository : IWalkRepository
	{
		private readonly NZWalksDbContext dbContext;

		public SQLWalkRepository(NZWalksDbContext dbContext)
		{
			this.dbContext = dbContext;
		}

		public async Task<Walk> CreateAsync(Walk walk)
		{
			await dbContext.Walk.AddAsync(walk);
			await dbContext.SaveChangesAsync();
			return walk;
		}

		public async Task<List<Walk>> GetAllAsync(string? filterOn = null, string? filterQuery = null,
			string? sortBy = null, bool isAscending = true, int pageNumber = 1, int pageSize = 1000)
		{
			var query = dbContext.Walk
				.Include(w => w.Difficulty)
				.Include(w => w.Region)
				.AsQueryable();

			// Filtering
			if (!string.IsNullOrWhiteSpace(filterOn) && !string.IsNullOrWhiteSpace(filterQuery))
			{
				switch (filterOn.Trim())
				{
					case "Name":
						query = query.Where(w => w.Name.Contains(filterQuery));
						break;
					case "Description":
						query = query.Where(w => w.Description.Contains(filterQuery));
						break;
				}
			}

			// Sorting
			if (!string.IsNullOrWhiteSpace(sortBy))
			{
				switch (sortBy.Trim())
				{
					case "Name":
						query = isAscending ? query.OrderBy(w => w.Name) : query.OrderByDescending(w => w.Name);
						break;
					case "LengthInKm":
						query = isAscending ? query.OrderBy(w => w.LengthInKm) : query.OrderByDescending(w => w.LengthInKm);
						break;
				}
			}

			// Pagination
			var skipResults = (pageNumber - 1) * pageSize;
			return await query.Skip(skipResults).Take(pageSize).ToListAsync();
		}

		public async Task<Walk?> GetByIdAsync(Guid id)
		{
			return await dbContext.Walk
				.Include(w => w.Difficulty)
				.Include(w => w.Region)
				.FirstOrDefaultAsync(x => x.Id == id);
		}

		public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
		{
			var existingWalk = await dbContext.Walk.FirstOrDefaultAsync(x => x.Id == id);
			if (existingWalk == null)
			{
				return null;
			}
			existingWalk.Name = walk.Name;
			existingWalk.Description = walk.Description;
			existingWalk.LengthInKm = walk.LengthInKm;
			existingWalk.DifficultyId = walk.DifficultyId;
			existingWalk.WalkImageUrl = walk.WalkImageUrl;

			await dbContext.SaveChangesAsync();
			return existingWalk;
		}

		public async Task<Walk?> DeleteAsync(Guid id)
		{
			var existingWalk = await dbContext.Walk.FirstOrDefaultAsync(y => y.Id == id);
			if (existingWalk == null)
			{
				return null;
			}
			dbContext.Walk.Remove(existingWalk);
			await dbContext.SaveChangesAsync();
			return existingWalk;
		}
	}
}