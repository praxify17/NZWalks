using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domains;

namespace NZWalks.API.Data
{
	public class NZWalksDbContext : DbContext
	{
		public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions) { }

		public DbSet<Difficulty> Difficulties { get; set; }
		public DbSet<Region> Region { get; set; }
		public DbSet<Walk> Walk { get; set; }
		public DbSet<Image> Images { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			var difficulties = new List<Difficulty>()
			{
				new Difficulty()
				{
					Id = Guid.Parse("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"), // valid original
					Name = "Easy"
				},
				new Difficulty()
				{
					Id = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e"),
					Name = "Medium"
				},
				new Difficulty()
				{
					Id = Guid.Parse("7c9e6679-7425-40de-944b-e07fc1f90ae7"),
					Name = "Hard"
				}
			};

			modelBuilder.Entity<Difficulty>().HasData(difficulties);

			var regions = new List<Region>()
			{
				new Region()
				{
					Id = Guid.Parse("e1f1c2d3-4a56-789b-8c9d-0e1f2a3b4c5d"),
					Code = "AKL",
					Name = "Auckland",
					RegionImageUrl = null
				},
				new Region()
				{
					Id = Guid.Parse("f2a3b4c5-5b67-89ac-9d0e-1f2a3b4c5d6e"),
					Code = "WLG",
					Name = "Wellington",
					RegionImageUrl = null
				},
				new Region()
				{
					Id = Guid.Parse("a3b4c5d6-6c78-90bd-0e1f-2a3b4c5d6e7f"),
					Code = "CHC",
					Name = "Christchurch",
					RegionImageUrl = null
				}
			};
			modelBuilder.Entity<Region>().HasData(regions);

			var walks = new List<Walk>()
			{
				new Walk()
				{
					Id = Guid.Parse("b4c5d6e7-7d89-01ce-1f2a-3b4c5d6e7f80"),
					Name = "Mount Eden Summit",
					Description = "A scenic walk to the summit of Mount Eden.",
					LengthInKm = 4.5,
					WalkImageUrl = null,
					DifficultyId = difficulties[0].Id,
					RegionId = regions[0].Id
				},
				new Walk()
				{
					Id = Guid.Parse("c5d6e7f8-8e90-12df-2a3b-4c5d6e7f8091"),
					Name = "Wellington Waterfront",
					Description = "A relaxing walk along Wellington's beautiful waterfront.",
					LengthInKm = 3.2,
					WalkImageUrl = null,
					DifficultyId = difficulties[0].Id,
					RegionId = regions[1].Id
				},
				new Walk()
				{
					Id = Guid.Parse("d6e7f809-9f01-23e0-3b4c-5d6e7f8091a2"),
					Name = "Christchurch Botanic Gardens",
					Description = "Explore the stunning flora of Christchurch Botanic Gardens.",
					LengthInKm = 2.8,
					WalkImageUrl = null,
					DifficultyId = difficulties[0].Id,
					RegionId = regions[2].Id
				}
			};
			modelBuilder.Entity<Walk>().HasData(walks);
		}
	}
}