namespace NZWalks.API.Models.DTO
{
	public class SubTypeDto
	{
		public int Id { get; init; }
		public string Name { get; init; }
		public uint? Year { get; init; }
		public bool? HideYear { get; init; }
		public string Image { get; init; }
		public int Sequence { get; init; } = 1000;
	}
}