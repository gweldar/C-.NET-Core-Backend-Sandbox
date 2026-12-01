using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EjerciciosApi.Data;
using EjerciciosApi.Models;
using EjerciciosApi.Dtos;
using Microsoft.AspNetCore.Identity;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
namespace EjerciciosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        UserManager<IdentityUser> _userManager;
        RoleManager<IdentityRole> _roleManager;
        IConfiguration _configuration;
        public AuthController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] AuthRegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("El email no puede estar vacio");
            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("La contraseña no puede estar vacia");
            if (dto.Rol != "Operario" && dto.Rol != "Supervisor")
                return BadRequest("El rol debe ser Operario o Supervisor");
            if (!await _roleManager.RoleExistsAsync(dto.Rol))
                await _roleManager.CreateAsync(new IdentityRole(dto.Rol));
            var user = new IdentityUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);
            await _userManager.AddToRoleAsync(user, dto.Rol);
            return Ok();
        }
         [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("El email no puede estar vacio");
            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("La contraseña no puede estar vacia");
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized("Credenciales incorrectas");
            var roles = await _userManager.GetRolesAsync(user);  // Obtener los roles del usuario
            var rol = roles.FirstOrDefault() ?? "Operario"; // Asignar el rol al usuario y sino el predeterminado si no se encuentra ninguno
            // Crear los claims para el token JWT guardo el id, email y rol del usuario dentro del token para no tener que ir a la base de datos a buscarlo cada vez 
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Role, rol)
            };
            //firma para rl token JWT standard para todos los programas
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiracion = DateTime.UtcNow.AddHours(8);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiracion,
                signingCredentials: creds
            );
            return Ok(new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiracion = expiracion,
                Rol = rol
            });
        }
    }
}