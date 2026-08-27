using AssetManagementWebApi.Dto;

namespace AssetManagementWebApi.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);

        Task<string?> LoginAsync(LoginDto dto);
    }
}
