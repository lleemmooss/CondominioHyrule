using CondominioHyrule.Application.Funcionario.Queries;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.UtilLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CondominioHyrule.API.Controllers
{
    [Route("api/login")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public LoginController(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Username e senha são obrigatórios.");

            var funcionario = await _unitOfWork.FuncionarioRepository.GetFuncionarioByUsername(request.Username);

            if (funcionario == null || !PasswordHelper.VerifyPassword(request.Password, funcionario.Password))
                return Unauthorized("Usuário ou senha inválidos.");

            var token = GenerateJwtToken(funcionario);

            return Ok(new { Token = token });
        }

        private string GenerateJwtToken(CondominioHyrule.Domain.Entities.Funcionario funcionario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:SecretKey"]); // pega do appsettings.json
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, funcionario.Username),
                new Claim(ClaimTypes.Role, funcionario.UserRole.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}

