using AnnyStore.Context;
using AnnyStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnnyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly AppDbContext _context;

        public UserController(UserManager<User> userManager, AppDbContext context, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public class RegisterUser
        {
            public string Email { get; set; } = string.Empty;
            public string NickName { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        public class LoginUser
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginUser value)
        {
            var user = _userManager.FindByEmailAsync(value.Email);
            if (user == null) return Unauthorized();

            var result = await _signInManager.PasswordSignInAsync(
                user.Result.NickName,
                value.Password,
                isPersistent: true,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                return Ok();
            } else
            {
                return Unauthorized();
            }
        }

        [HttpPost("Signin")]
        public async Task<IActionResult> Register([FromBody] RegisterUser value)
        {
            var user = new User
            {
                Email = value.Email,
                NickName = value.NickName,
            };

            var result = await _userManager.CreateAsync(user, value.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            var newCart = new Cart { UserId = user.Id };

            _context.Carts.Add(newCart);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("Logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok();
        }

        [HttpPost("UploadProfilePicture")]
        [Authorize]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { Error = "Nenhum arquivo enviado." });

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            // Converte o arquivo para byte[]
            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                user.ProfilePicture = memoryStream.ToArray();
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok();
        }

        [HttpGet("ProfilePictureRaw")]
        [Authorize]
        public async Task<IActionResult> GetProfilePictureRaw()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            if (user.ProfilePicture == null || user.ProfilePicture.Length == 0)
                return NotFound();

            return File(user.ProfilePicture, "image/png");
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUser()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }
            return Ok(new { user.ProfilePicture, user.NickName, user.Email, user.Id });
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateUser([FromBody] RegisterUser value)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            if(await _userManager.CheckPasswordAsync(user, value.Password) == false)
            {
                return BadRequest(new { Error = "InvalidPassword" });
            }

            user.Email = value.Email;
            user.NickName = value.NickName;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok(new { user.NickName, user.Email, user.Id });
        }
    }
}
