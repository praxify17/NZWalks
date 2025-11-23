using Microsoft.AspNetCore.Mvc;
using NZWalks.UI.Models.DTO;

namespace NZWalks.UI.Controllers
{
	public class ProductController : Controller
	{
		private readonly IHttpClientFactory httpClientFactory;

		public ProductController(IHttpClientFactory httpClientFactory)
		{
			this.httpClientFactory = httpClientFactory;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var response = new List<ProductDto>();
			try
			{
				var client = httpClientFactory.CreateClient();
				using var httpResponseMessage = await client.GetAsync("https://localhost:7151/api/product");
				httpResponseMessage.EnsureSuccessStatusCode();

				var products = await httpResponseMessage.Content.ReadFromJsonAsync<IEnumerable<ProductDto>>()
					?? Enumerable.Empty<ProductDto>();

				response.AddRange(products);
			}
			catch
			{
				throw;
			}
			return View(response);
		}

		[HttpGet]
		public IActionResult Add()
		{
			return View();
		}
	}
}
