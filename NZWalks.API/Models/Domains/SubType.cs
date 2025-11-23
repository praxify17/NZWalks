namespace NZWalks.API.Models.Domains
{
	public class SubType
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string Image {  get; set; }
		public  uint? Year { get; set; }
		public  string Slug { get; set; }
		public  int Sequence { get; set; }
		public bool? HasInStockUnits { get; set; }
	}
}