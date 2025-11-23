using AutoMapper;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;

namespace NZWalks.API.Mappings
{
	public class AutoMapperProfiles : Profile
	{
		public AutoMapperProfiles()
		{
			// Region mappings
			CreateMap<Region, RegionDto>().ReverseMap();
			CreateMap<AddRegionRequestDto, Region>().ReverseMap();
			CreateMap<UpdateReqionRequestDto, Region>().ReverseMap();

			// Walk mappings
			CreateMap<Walk, AddWalkRequestDto>().ReverseMap();
			CreateMap<Walk, WalkDto>().ReverseMap();
			CreateMap<UpdateWalkRequestDto, Walk>().ReverseMap(); // Added

			// Difficulty mappings
			CreateMap<Difficulty, DifficultyDto>().ReverseMap();

			CreateMap<AddProductRequestDto, AddProductRequestDto>().ReverseMap();
			CreateMap<Product, ProductDto>().ReverseMap();

			// Removed incorrect mapping: UpdateReqionRequestDto <-> Difficulty
		}
	}
}