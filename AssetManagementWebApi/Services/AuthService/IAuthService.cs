using AssetManagementWebApi.Dto;

namespace AssetManagementWebApi.Services.AuthService
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);

        Task<string?> LoginAsync(LoginDto dto);
    }
}
