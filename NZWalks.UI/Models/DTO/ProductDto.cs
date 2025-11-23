using NZWalks.UI.Models.DTO;

namespace NZWalks.UI.Models.DTO
{
	public class ProductDto
	{
		public int ProductId { get; set; }
		public Guid IdGuid { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public string Condition { get; set; }
		public string Image { get; set; }
		public uint? Year { get; set; }
		public bool HideYear { get; set; }
		public int Sequence { get; set; }
		public bool IsShop { get; set; }
		public bool IsReserved { get; set; }
		public bool IsInStock { get; set; }
		public decimal? DestinationCharge { get; set; }
		public decimal? TariffSurcharge { get; set; }
		public decimal? MSRP { get; set; }
		public decimal? MinPrice { get; set; }
		public decimal? MaxPrice { get; set; }

		public decimal? Price { get; set; }
		public decimal? DMSPrice { get; set; }
		public string PriceLabel { get; set; }
		public bool IsCallForPrice { get; set; }

		public bool? SaleActive { get; set; }
		public string SaleDescription { get; set; }
		public DateTime? SaleStartDate { get; set; }
		public DateTime? SaleEndDate { get; set; }
		public string SalePricingRuleType { get; set; }
		public decimal? SalePricingRuleValue { get; set; }
		public decimal? SalePrice { get; set; }
		public bool ShowSaleBanner { get; set; }
		public int TypeId { get; set; }
		public int SubTypeId { get; set; }

		public int BrandId { get; set; }
		public BrandDto Brand { get; set; }
		public TypeDto Type { get; set; }
		public SubTypeDto SubType { get; set; }

	}
}