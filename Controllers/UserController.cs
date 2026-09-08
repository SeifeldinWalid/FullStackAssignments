using DotNet_Template_31.DTOs;
using DotNet_Template_31.Models;
using DotNet_Template_31.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DotNet_Template_31.Controllers
{
    [ApiController]
    [Route("/api/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateUser(CreateUserRequestDto newUser)
        {
            // 1. FIX: Await the task first, don't put it inside Ok()
            await _userService.Register(newUser);

            // Then return a success message or just Ok()
            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult> Login(UserLoginRequestDto user)
        {
            var token = await _userService.Login(user);

            // 2. FIX: Check if token is null (invalid credentials)
            if (token == null)
            {
                return Unauthorized(new { message = "Invalid email or password" });
            }

            return Ok(new { accesToken = token });
        }

        [HttpGet]
        [Authorize(Roles = "Admin", Policy = "ITAdmin")]
        public async Task<ActionResult> GetAll()
        {
            return Ok(await _userService.GetAll());
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var department = User.FindFirst("Department")?.Value;

            return Ok(new { userId, email, role, department });
        }
    }
}
