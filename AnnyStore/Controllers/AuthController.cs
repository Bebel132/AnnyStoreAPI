using AnnyStore.Context;
using AnnyStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnnyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly AppDbContext _context;

        public AuthController(UserManager<User> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public class RegisterUser
        {
            public string Email { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
        }

        [HttpPost("Signin")]
        public async Task<IActionResult> Register([FromBody] RegisterUser value)
        {
            var user = new User
            {
                Email = value.Email,
                UserName = value.Username,
            };

            var result = await _userManager.CreateAsync(user, value.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            var newCart = new Cart{ UserId = user.Id };

            _context.Carts.Add(newCart);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
