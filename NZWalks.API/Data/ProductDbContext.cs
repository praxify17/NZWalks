using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Data
{
	public class ProductDbContext : DbContext
	{
		public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options){}
		public DbSet<Product> Product { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Product>(entity =>
			{
				entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
				entity.Property(e => e.DMSPrice).HasColumnType("decimal(18,2)");
				entity.Property(e => e.DestinationCharge).HasColumnType("decimal(18,2)");
				entity.Property(e => e.MSRP).HasColumnType("decimal(18,2)");
				entity.Property(e => e.MaxPrice).HasColumnType("decimal(18,2)");
				entity.Property(e => e.MinPrice).HasColumnType("decimal(18,2)");
				entity.Property(e => e.SalePrice).HasColumnType("decimal(18,2)");
				entity.Property(e => e.SalePricingRuleValue).HasColumnType("decimal(18,2)");
				entity.Property(e => e.TariffSurcharge).HasColumnType("decimal(18,2)");
			});

			// Seed Brands
			var brand1Id = -1;
			var brand2Id = -2;

			modelBuilder.Entity<Brand>().HasData(
				new Brand
				{
					Id = brand1Id,
					Name = "BrandA",
					ProductOwnerName = "OwnerA",
					EngageName = "EngageA",
					Logo = "logoA.png",
					Image = "imageA.png",
					ExternalUrl = "https://brandA.com",
					Industry = "Tech",
					Sequence = 1000
				},
				new Brand
				{
					Id = brand2Id,
					Name = "BrandB",
					ProductOwnerName = "OwnerB",
					EngageName = "EngageB",
					Logo = "logoB.png",
					Image = "imageB.png",
					ExternalUrl = "https://brandB.com",
					Industry = "Electronics",
					Sequence = 1001
				}
			);

			// Seed Types
			var type1Id = -1;
			var type2Id = -2;
			modelBuilder.Entity<TypeDomain>().HasData(
				new TypeDomain { Id = type1Id, Name = "Electronics" },
				new TypeDomain { Id = type2Id, Name = "Accessories" }
			);

			// Seed SubTypes
			var subType1Id = -1;
			var subType2Id = -2;
			modelBuilder.Entity<SubType>().HasData(
				new SubType
				{
					Id = subType1Id,
					Name = "Gaming",
					Image = "gaming.png",
					Year = 2024,
					Slug = "gaming",
					Sequence = 1,
					HasInStockUnits = true
				},
				new SubType
				{
					Id = subType2Id,
					Name = "Business",
					Image = "business.png",
					Year = 2023,
					Slug = "business",
					Sequence = 2,
					HasInStockUnits = false
				}
			);

			// Seed Products with all required properties
			var products = new List<Product>
			{
				new Product
				{
					ProductId = -1,
					IdGuid = Guid.Parse("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"),
					Name = "Laptop",
					Description = "A high-performance laptop",
					Price = 999.99M,
					BrandId = brand1Id,
					TypeId = type1Id,
					SubTypeId = subType1Id,
					Condition = "New",
					Image = "laptop.png",
					Year = 2024,
					HideYear = false,
					Sequence = 1,
					IsShop = true,
					IsReserved = false,
					IsInStock = true,
					DestinationCharge = 50.00M,
					TariffSurcharge = 10.00M,
					MSRP = 1099.99M,
					MinPrice = 950.00M,
					MaxPrice = 1200.00M,
					DMSPrice = 980.00M,
					PriceLabel = "Special Offer",
					IsCallForPrice = false,
					SaleActive = true,
					SaleDescription = "Spring Sale",
					SaleStartDate = new DateTime(2025, 11, 7, 12, 0, 0, DateTimeKind.Utc),
					SaleEndDate = new DateTime(2025, 11, 27, 12, 0, 0, DateTimeKind.Utc),
					SalePricingRuleType = "Discount", // Required property
					SalePricingRuleValue = 100.00M,
					SalePrice = 899.99M,
					ShowSaleBanner = true
				},
				new Product
				{
					ProductId = -2,
					IdGuid = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e"),
					Name = "Smartphone",
					Description = "A latest model smartphone",
					Price = 699.99M,
					BrandId = brand2Id,
					TypeId = type1Id,
					SubTypeId = subType2Id,
					Condition = "New",
					Image = "smartphone.png",
					Year = 2024,
					HideYear = false,
					Sequence = 2,
					IsShop = true,
					IsReserved = false,
					IsInStock = true,
					DestinationCharge = 30.00M,
					TariffSurcharge = 5.00M,
					MSRP = 749.99M,
					MinPrice = 650.00M,
					MaxPrice = 800.00M,
					DMSPrice = 690.00M,
					PriceLabel = "Best Seller",
					IsCallForPrice = false,
					SaleActive = false,
					SaleDescription = "No Sale", // Provide a default value
					SaleStartDate = null,
					SaleEndDate = null,
					SalePricingRuleType = "None", // Provide a default value
					SalePricingRuleValue = null,
					SalePrice = null,
					ShowSaleBanner = false
				},
				new Product
				{
					ProductId = -3,
					IdGuid = Guid.Parse("7c9e6679-7425-40de-944b-e07fc1f90ae7"),
					Name = "Headphones",
					Description = "Noise-cancelling headphones",
					Price = 199.99M,
					BrandId = brand1Id,
					TypeId = type2Id,
					SubTypeId = subType1Id,
					Condition = "Refurbished",
					Image = "headphones.png",
					Year = 2023,
					HideYear = true,
					Sequence = 3,
					IsShop = false,
					IsReserved = true,
					IsInStock = false,
					DestinationCharge = 15.00M,
					TariffSurcharge = 2.00M,
					MSRP = 249.99M,
					MinPrice = 180.00M,
					MaxPrice = 220.00M,
					DMSPrice = 195.00M,
					PriceLabel = "Clearance",
					IsCallForPrice = true,
					SaleActive = true,
					SaleDescription = "Limited Time",
					SaleStartDate = new DateTime(2025, 11, 2, 12, 0, 0, DateTimeKind.Utc),
					SaleEndDate = new DateTime(2025, 11, 17, 12, 0, 0, DateTimeKind.Utc),
					SalePricingRuleType = "Flat", // Required property
					SalePricingRuleValue = 20.00M,
					SalePrice = 179.99M,
					ShowSaleBanner = true
				}
			};

			modelBuilder.Entity<Product>().HasData(products);
		}
	}
}
