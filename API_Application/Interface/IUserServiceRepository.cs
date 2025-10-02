using API_Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_Application.Interface
{
    public interface IUserServiceRepository
    {
        Task<UserResponse> GetLoginAsync(UserRequest userRequest, Dictionary<string, string> ExtraParams);
        Task<RefreshTokenResponse> SaveRefreshTokenAsync(RefreshTokenRequest refreshTokenRequest);
    }
}
