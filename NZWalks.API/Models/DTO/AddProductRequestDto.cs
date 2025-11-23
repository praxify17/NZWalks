using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.DTO
{
	public class AddProductRequestDto
	{
		[Required]
		public string Name { get; set; }
		[Required]
		[MaxLength(500, ErrorMessage = "Description has to be maximum of 500 characters")]
		public string Description { get; set; }
		public decimal Price { get; set; }

	}
}
