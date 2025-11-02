using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class RegionsController : ControllerBase
	{
		private readonly NZWalksDbContext dbContext;
		private readonly IRegionRepository regionRepository;
		private readonly IMapper mapper;

		public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository,
			IMapper mapper)
		{
			this.dbContext = dbContext;
			this.regionRepository = regionRepository;
			this.mapper = mapper;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			//Get Data from database - Domain models
			var regionsDomain = await regionRepository.GetAllAsync();

			//Map & return domain models to dto
			return Ok(mapper.Map<List<RegionDto>>(regionsDomain));
		}

		[HttpGet]
		[Route("id")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var regionDomain = await regionRepository.GetByIdAsync(id);
			if (regionDomain == null)
			{
				return NotFound();
			}
			return Ok(mapper.Map<RegionDto>(regionDomain));
		}

		[HttpPost]
		[ValidateModelAttribute]
		public async Task<IActionResult> CreateRegion(AddRegionRequestDto addRegionRequestDto)
		{
			var regionDomainModel = mapper.Map<Region>(addRegionRequestDto);

			//Use model to create Region
			regionDomainModel = await regionRepository.CreateAsync(regionDomainModel);

			//Map domain model back to dto
			var regionDto = mapper.Map<RegionDto>(regionDomainModel);

			return CreatedAtAction(nameof(GetById), new { id = regionDomainModel.Id }, regionDto);
		}

		[HttpPut]
		[Route("{id:Guid}")]
		[ValidateModelAttribute]
		public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateReqionRequestDto updateReqionRequestDto)
		{
			var regionDomainModel = mapper.Map<Region>(updateReqionRequestDto);

			regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);

			if (regionDomainModel == null)
			{
				return NotFound();
			}
			return Ok(mapper.Map<RegionDto>(regionDomainModel));
		}

		[HttpDelete]
		[Route("{id:Guid}")]
		public async Task<IActionResult> Delete([FromRoute] Guid id)
		{ 
			var regionDomainModel = await regionRepository.DeleteAsync(id);
			if (regionDomainModel == null)
			{
				return NotFound();
			}
			return Ok(mapper.Map<RegionDto>(regionDomainModel));
		}
	}
}