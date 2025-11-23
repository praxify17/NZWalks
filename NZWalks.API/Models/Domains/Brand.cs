namespace NZWalks.API.Models.Domains
{
	public class Brand
	{
		public int Id { get; init; }
		public string Name { get; init; }
		public string ProductOwnerName { get; init; }
		public string EngageName { get; init; }
		public string Logo { get; init; }
		public string Image { get; init; }
		public string ExternalUrl { get; init; }
		public string Industry { get; init; }
		public int Sequence { get; init; } = 1000;
	}
}