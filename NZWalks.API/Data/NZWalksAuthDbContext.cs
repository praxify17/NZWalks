using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NZWalks.API.Data
{
	public class NZWalksAuthDbContext : IdentityDbContext
	{
		public NZWalksAuthDbContext(DbContextOptions<NZWalksAuthDbContext> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			var readerRoleId = "926944f5-e89c-4843-8da9-03b3beaaf698";
			var writerRoleId = "a3f1c2d3-4b56-789c-8d9e-0f1e2a3b4c5d";

			var roles = new List<IdentityRole>
			{
				new IdentityRole
				{
					Id = writerRoleId,
					ConcurrencyStamp = writerRoleId,
					Name = "Writer",
					NormalizedName = "WRITER".ToUpper()
				},
				new IdentityRole
			{
				Id = readerRoleId,
				ConcurrencyStamp = readerRoleId,
				Name = "Reader",
				NormalizedName = "READER".ToUpper()
				}
			};
			builder.Entity<IdentityRole>().HasData(roles);
		}
	}
}
