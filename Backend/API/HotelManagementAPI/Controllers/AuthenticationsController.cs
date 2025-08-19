using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationsController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IConfiguration _configuration;

        public AuthenticationsController(IAuthenticationService authenticationService, IConfiguration configuration)
        {
            _authenticationService = authenticationService;
            _configuration = configuration;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Authentication>> GetAuthentications()
        {
            var authentications = _authenticationService.GetAuthentications();
            return Ok(authentications);
        }

        [HttpGet("{username}")]
        public ActionResult<Authentication> GetAuthentication(string username)
        {
            var authentication = _authenticationService.GetAuthenticationByUsername(username);
            if (authentication == null)
            {
                return NotFound($"Authentication with Username '{username}' not found.");
            }
            return Ok(authentication);
        }

        [HttpPost]
        public ActionResult<Authentication> PostAuthentication([FromBody] AuthenticationDTO authenticationDto)
        {
            if (authenticationDto == null || string.IsNullOrEmpty(authenticationDto.Username))
                return BadRequest("Username is required.");
            if (string.IsNullOrEmpty(authenticationDto.Password))
                return BadRequest("Password is required.");
            if (string.IsNullOrEmpty(authenticationDto.RoleName))
                return BadRequest("RoleName is required.");

            var authentication = new Authentication
            {
                Username = authenticationDto.Username,
                PasswordHash = authenticationDto.Password, // Hashed in SaveAuthentication
                RoleName = authenticationDto.RoleName,
                Status = authenticationDto.Status ?? true
            };

            try
            {
                _authenticationService.SaveAuthentication(authentication);
                return CreatedAtAction(nameof(GetAuthentication), new { username = authentication.Username }, authentication);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Authentication: {ex.Message}");
            }
        }

        [HttpPut("{username}")]
        public IActionResult PutAuthentication(string username, [FromBody] AuthenticationDTO authenticationDto)
        {
            if (authenticationDto == null)
                return BadRequest("Authentication data is required.");

            var existingAuth = _authenticationService.GetAuthenticationByUsername(username);
            if (existingAuth == null)
                return NotFound($"Authentication with Username '{username}' not found.");

            existingAuth.PasswordHash = authenticationDto.Password ?? existingAuth.PasswordHash;
            existingAuth.RoleName = authenticationDto.RoleName ?? existingAuth.RoleName;
            existingAuth.Status = authenticationDto.Status ?? existingAuth.Status;

            try
            {
                _authenticationService.UpdateAuthentication(existingAuth);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update Authentication: {ex.Message}");
            }
        }

        [HttpDelete("{username}")]
        public IActionResult DeleteAuthentication(string username)
        {
            var authentication = _authenticationService.GetAuthenticationByUsername(username);
            if (authentication == null)
                return NotFound($"Authentication with Username '{username}' not found.");

            try
            {
                _authenticationService.DeleteAuthentication(authentication);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Authentication: {ex.Message}");
            }
        }

        [HttpPost("login")]
        public ActionResult<LoginResponseDTO> Login([FromBody] LoginRequestDTO loginRequest)
        {
            if (loginRequest == null || string.IsNullOrEmpty(loginRequest.Username) || string.IsNullOrEmpty(loginRequest.Password))
                return BadRequest("Username and Password are required.");

            var auth = _authenticationService.Login(loginRequest.Username, loginRequest.Password);
            if (auth == null)
                return Unauthorized("Invalid username or password.");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, auth.Username),
                    new Claim(ClaimTypes.Role, auth.RoleName)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            var response = new LoginResponseDTO
            {
                Username = auth.Username,
                RoleName = auth.RoleName,
                Token = tokenString
            };

            return Ok(response);
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequestDTO request)
        {
            try
            {
                _authenticationService.Register(request);
                return Ok("Registration successful.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to register: {ex.Message}");
            }
        }
    }
}