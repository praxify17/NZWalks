using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.Models.DTO;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly UserManager<IdentityUser> userManager;
		private readonly ITokenRepository tokenRepository;
		private readonly ILogger<AuthController> logger;

		public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository, ILogger<AuthController> logger)
		{
			this.userManager = userManager;
			this.tokenRepository = tokenRepository;
			this.logger = logger;
		}

		[HttpPost("Register")]
		public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
		{
			// Model validation is automatic with [ApiController], but we can still inspect for logging.
			if (!ModelState.IsValid)
			{
				logger.LogWarning("Register model validation failed: {Errors}",
					string.Join(" | ", ModelState.SelectMany(kvp => kvp.Value!.Errors.Select(e => $"{kvp.Key}:{e.ErrorMessage}"))));
				return ValidationProblem(ModelState);
			}

			var identityUser = new IdentityUser
			{
				UserName = registerRequestDto.UserName,
				Email = registerRequestDto.UserName
			};

			var identityResult = await userManager.CreateAsync(identityUser, registerRequestDto.Password);

			if (!identityResult.Succeeded)
			{
				// Surface Identity password/username policy errors
				var errors = identityResult.Errors.Select(e => e.Description).ToArray();
				return BadRequest(new { message = "User registration failed", errors });
			}

			if (registerRequestDto.Roles is { Length: > 0 })
			{
				var rolesResult = await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);
				if (!rolesResult.Succeeded)
				{
					var roleErrors = rolesResult.Errors.Select(e => e.Description).ToArray();
					return BadRequest(new { message = "User created but assigning roles failed", errors = roleErrors });
				}
			}

			return Ok(new { message = "User registered successfully" });
		}

		[HttpPost]
		[Route("Login")]
		public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
		{
			var identityUser = await userManager.FindByEmailAsync(loginRequestDto.UserName);
			if (identityUser != null)
			{
				var isPasswordValid = await userManager.CheckPasswordAsync(identityUser, loginRequestDto.Password);
				if (isPasswordValid)
				{
					//Get uer roles
					var userRoles = await userManager.GetRolesAsync(identityUser);
					if (userRoles != null)
					{
						//Create a token and return reponse
						var jwtToken = tokenRepository.CreateJWTToken(identityUser, userRoles.ToList());
						var response = new LoginResponseDto
						{
							JwtToken = jwtToken
						};
						return Ok(response);
					}
				}
			}
			return BadRequest(new { message = "Invalid username or password" });
		}
	}
}