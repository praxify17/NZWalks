using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
	public class UpdateWalkRequestDto
	{
		[Required]
		[MaxLength(100, ErrorMessage = "Name has to be maximum of 100 characters")]
		public string Name { get; set; }
		[Required]
		[MaxLength(500, ErrorMessage = "Description has to be maximum of 500 characters")]
		public string Description { get; set; }
		[Required]
		[Range(0, 500, ErrorMessage = "LengthInKm has to be between 0 and 500")]
		public double LengthInKm { get; set; }
		public string? WalkImageUrl { get; set; }

		public Guid DifficultyId { get; set; }
		public Guid RegionId { get; set; }
	}
}
