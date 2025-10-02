using API_Application.DTOs;
using API_Application.Interface;
using API_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_Domain.Services
{
    public class UserService : IUserService
    {
        private readonly IUserServiceRepository _UserServiceRepository;

        public UserService(IUserServiceRepository UserServiceRepository)
        {
            _UserServiceRepository = UserServiceRepository;
        }

        public async Task<UserResponse> GetLoginAsync(UserRequest userRequest, Dictionary<string, string> extraParams)
        {
            var LoginResponse = await _UserServiceRepository.GetLoginAsync(userRequest, extraParams);
            return LoginResponse;
        }
        public async Task<RefreshTokenResponse> SaveRefreshTokenAsync(RefreshTokenRequest refreshTokenRequest)
        {
            var SaveRefreshTokenResp = await _UserServiceRepository.SaveRefreshTokenAsync(refreshTokenRequest);
            return SaveRefreshTokenResp;
        }
    }
}
