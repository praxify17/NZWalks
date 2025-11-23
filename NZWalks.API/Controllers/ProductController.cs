using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Data;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProductController : ControllerBase
	{
		private readonly IProductRepository productRepository;
		private readonly IMapper mapper;
		private readonly ProductDbContext productDbContext;

		public ProductController(IProductRepository productRepository,
			IMapper mapper, ProductDbContext productDbContext)
		{
			this.productRepository = productRepository;
			this.mapper = mapper;
			this.productDbContext = productDbContext;
		}

		[HttpGet]
		public async Task<IActionResult> GetAllProducts()
		{
			var productDomainModel = await productRepository.GetAllProductAsync();
			return Ok(mapper.Map<List<ProductDto>>(productDomainModel));
		}

		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetProductById([FromRoute] Guid id)
		{
			var productDomainModel = await productRepository.GetProductByIdAsync(id);
			if (productDomainModel == null)
			{
				return NotFound();
			}
			return Ok(mapper.Map<ProductDto>(productDomainModel));
		}

		[HttpPost]
		public async Task<IActionResult> CreateProduct([FromBody] AddProductRequestDto productDto)
		{
			var productDomainModel = mapper.Map<Product>(productDto);
			var createdProduct = await productRepository.CreateProductAsync(productDomainModel);
			var createdProductDto = mapper.Map<ProductDto>(createdProduct);
			return CreatedAtAction(nameof(GetAllProducts), new { id = createdProductDto.IdGuid }, createdProductDto);
		}
	}
}
