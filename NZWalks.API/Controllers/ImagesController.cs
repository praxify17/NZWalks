using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.Domains;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ImagesController : ControllerBase
	{
		private readonly ImagesController imagesController;
		private readonly IImageRepository imageRepository;

		public ImagesController(IImageRepository imageRepository)
		{
			this.imageRepository = imageRepository;
		}

		// POST: api/Images/Upload
		[HttpPost]
		[Route("Upload")]
		public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto imageUploadRequestDto)
		{
			ValidateFileUpload(imageUploadRequestDto);
			if (ModelState.IsValid)
			{
				//Convert dto to domain model
				var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Images", imageUploadRequestDto.FileName);
				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await imageUploadRequestDto.File.CopyToAsync(stream);
				}
				var imageDomainModel = new Image
				{
					FileName = imageUploadRequestDto.FileName,
					File = imageUploadRequestDto.File,
					FileDescription = imageUploadRequestDto.FileDescription,
					FileExtenstion = Path.GetExtension(imageUploadRequestDto.File.FileName),
					FileSizeInBytes = imageUploadRequestDto.File.Length,
				};
				//Create repository call to save image details in the database if needed
				await imageRepository.Upload(imageDomainModel);
				return Ok(imageDomainModel);

			}
			return BadRequest(ModelState);
		}

		private void ValidateFileUpload(ImageUploadRequestDto imageUploadRequestDto)
		{
			var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
			if (allowedExtensions.Contains(Path.GetExtension(imageUploadRequestDto.File.FileName).ToLower()) == false)
			{
				ModelState.AddModelError("File", "Unsupported file extension. Only .jpg, .jpeg, .png are allowed.");
			}
			if (imageUploadRequestDto.File.Length > 10485760)
			{
				ModelState.AddModelError("File", "File size exceeds the 10MB limit.");
			}
		}
	}
}
