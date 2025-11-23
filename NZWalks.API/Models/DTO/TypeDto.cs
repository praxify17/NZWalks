namespace NZWalks.API.Models.DTO
{
	public class TypeDto
	{
		public int Id { get; init; }
		public string Name { get; init; }
		public int Sequence { get; init; } = 1000;

		public static TypeDto Empty { get; } = new TypeDto();
	}
}