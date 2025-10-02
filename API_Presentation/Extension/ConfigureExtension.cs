using API_Application.DTOs;
using API_Application.Interface;
using API_Domain.Interfaces;
using API_Domain.Services;
using API_Infrastructure.Context;
using API_Infrastructure.Implementation;

namespace API_Presentation.Extension
{
    public static class ConfigureExtension
    {
        public static IServiceCollection AddCustomServices(this IServiceCollection services,IConfiguration configuration)
        {
            // Add more services here...
            var connecionstring= configuration.GetSection("ConnectionStrings").Get<ConnectionDetails>();
            var JwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
     

            services.AddSingleton<ConnectionDetails>(connecionstring);
            services.AddSingleton<JwtSettings>(JwtSettings);
            services.AddSingleton<DapperContext>();

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserServiceRepository, UserServiceRepository>();
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();


            return services;
        }
    }
}
