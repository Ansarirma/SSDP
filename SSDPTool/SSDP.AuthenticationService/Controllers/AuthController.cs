using Microsoft.AspNetCore.Mvc;
using SSDP.Common.Models;
using SSDP.AuthenticationService.Interfaces;
using Microsoft.AspNetCore.Authorization;
using SSDP.Database.Interfaces;

namespace SSDP.AuthenticationService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IUserRepository _userRespository;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IAuthService authService, IUserRoleRepository userRoleRepository, IUserRepository userRespository, ILogger<AuthController> logger)
        {
            _authService = authService;
            _userRoleRepository = userRoleRepository;
            _userRespository = userRespository;
            _logger = logger;
        }
        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginModel request)
        {
            var token = await _authService.AuthenticateAsync(request);

            if (token == null)
            {
                return Unauthorized(new { Message = $"Invalid credentials or Active Directory validation failed. Please contact application Admin" });
            }

            return Ok(new { Token = token });
        }
        [HttpGet("RenewToken")]
        [Authorize(Roles = "Super User,Standard User,Manager")]
        public async Task<IActionResult> RenewToken()
        {
            string userID = User.FindFirst("UserID")!.Value;

            ResponseLoginModel userModel = await _authService.GetUser(userID);
            var token = await _authService.RenewToken(userModel);
            return Ok(token);
        }
        [HttpGet("Logout")]
        [Authorize(Roles = "Super User,Standard User,Manager")]
        public async Task<IActionResult> Logout()
        {
            string userID = User.FindFirst("UserID")!.Value;
            ResponseLoginModel userModel = await _authService.GetUser(userID);
            var return_value =  await _authService.Logout(userModel);
            return Ok(return_value);
        }
    }
}
