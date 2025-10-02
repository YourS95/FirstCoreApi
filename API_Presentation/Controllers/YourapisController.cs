using API_Application.DTOs;
using API_Domain.Interfaces;
using API_Domain.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using System.Threading.Tasks;

namespace API_Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YourapisController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtTokenGenerator _IJwtTokenGenerator;
        public YourapisController(IUserService userService, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userService = userService;
            _IJwtTokenGenerator = jwtTokenGenerator;
        }
     
      
        [HttpPost("login")]
        public async Task<ApiResponse<userApiResponse>> GetLoginAsync([FromBody] UserRequest _userRequest)
        {
            var apiResponse = new ApiResponse<userApiResponse>();
            try
            {
                // Collect extra params if any
                var extraParams = new Dictionary<string, string>();

                if (_userRequest?.ExtraParams != null)
                {
                    foreach (var kv in _userRequest.ExtraParams)
                    {
                        extraParams[kv.Key] = kv.Value.ToString();
                    }
                }

                // Call your service to validate login
                var userResponse = await _userService.GetLoginAsync(_userRequest, extraParams);

                if (userResponse != null && userResponse.StatusCode == "0")
                {
                    // Generate token after successful login
                    var tokenResponse = await _IJwtTokenGenerator.GenerateTokenAsync(_userRequest);

                    if (tokenResponse != null)
                    {
                        if (tokenResponse.StatusCode == "0")
                        {
                            apiResponse.StatusCode = "0";
                            apiResponse.StatusMessage = "Success";

                            // Create UserResponse from tokenResponse
                            apiResponse.Data = new userApiResponse
                            {
                                Token = tokenResponse.Data[0].Token,
                                RefreshToken = tokenResponse.Data[0].RefreshToken
                            };

                            return apiResponse;
                        }
                        else
                        {
                            // Token generation failed
                            apiResponse.StatusCode = tokenResponse.StatusCode;
                            apiResponse.StatusMessage = tokenResponse.StatusMessage;
                            return apiResponse;
                        }
                    }
                    else
                    {
                        apiResponse.StatusCode = "1";
                        apiResponse.StatusMessage = "Failed to generate token.";
                        return apiResponse;
                    }
                }
                else
                {
                    apiResponse.StatusCode = userResponse?.StatusCode ?? "1";
                    apiResponse.StatusMessage = userResponse?.StatusMessage ?? "Invalid login credentials.";
                    return apiResponse;
                }
            }
            catch (Exception ex)
            {
                // Log exception here if you want
                apiResponse.StatusCode = "1";
                apiResponse.StatusMessage = $"An error occurred: {ex.Message}";
                return apiResponse;
            }
        }





    }
}
