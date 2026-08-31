using AssetManagementWebApi.Repositories.AssetRepository;
using AssetManagementWebApi.Repositories.AssetRequestRepository;
using AssetManagementWebApi.Repositories.UserRepository;
using AssetManagementWebApi.Services.AssetService;
using AssetManagementWebApi.Services.AssignmentService;
using AssetManagementWebApi.Services.AuthService;
using AssetManagementWebApi.Services.RequestService;
using AssetManagementWebApi.DataAccess;

namespace AssetManagementWebApi.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Repositories
            services.AddScoped<IAssetRepository, AssetRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAssetRequestRepository, AssetRequestRepository>();

            // UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Services
            services.AddScoped<IAssetService, AssetService>();
            services.AddScoped<IAssignmentService, AssignmentService>();
            services.AddScoped<IRequestService, RequestService>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}