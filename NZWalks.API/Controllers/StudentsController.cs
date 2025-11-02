using Microsoft.AspNetCore.Mvc;

namespace NZWalks.API.Controllers
{
	[Route("api/controller")]
	[ApiController]
	public class StudentsController : Controller
	{
		[HttpGet]
		public IActionResult GetAllStudents()
		{
			string[] studentNames = ["John", "James", "Prashant", "Dhwanit"];

			return Ok(studentNames);
		}
	}
}
