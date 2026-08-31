using AssetManagementSystem.Enums;
using AssetManagementWebApi.Dto;
using AssetManagementWebApi.Enums;
using AssetManagementWebApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AssetManagementWebApi.Constants;
using AssetManagementWebApi.DataAccess;
namespace AssetManagementWebApi.Services.AuthService
{
    public class AuthService : IAuthService 
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }
        public async Task RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
            if(existingUser != null)
            {
                throw new InvalidOperationException(Constant.UserAlreadyExists);
            }
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Role = UserRole.Employee
            };

            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, dto.Password);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
            if (user == null)  throw new UnauthorizedAccessException(Constant.InvalidCredentials);
            var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed) throw new UnauthorizedAccessException(Constant.InvalidCredentials);
            return CreateToken(user);
        }
        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var secretKey = _configuration["AppSettings:Token"];
            var issuer = _configuration["AppSettings:Issuer"];
            var audience = _configuration["AppSettings:Audience"];
            var expirationMinutes = _configuration.GetValue<int>("AppSettings:ExpirationMinutes");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
