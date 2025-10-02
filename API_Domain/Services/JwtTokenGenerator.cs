using API_Application.DTOs;
using API_Application.Interface;
using API_Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace API_Domain.Services
{
    public class JwtTokenGenerator:IJwtTokenGenerator
    {
        private readonly IUserServiceRepository _UserServiceRepository;
        private readonly JwtSettings _jwtSettings;

        public JwtTokenGenerator(JwtSettings jwtSettings, IUserServiceRepository userServiceRepository)
        {
            _UserServiceRepository = userServiceRepository;
            _jwtSettings = jwtSettings;
        }

        public async Task<TokenResponse> GenerateTokenAsync(UserRequest userRequest)
        {
            var claims=new List<Claim>();
            {
                new Claim(ClaimTypes.Name, userRequest.UserId);
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString());
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha512);

            var jwttoken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToInt32(_jwtSettings.AccessTokenExpirationMinutes)),
                signingCredentials: creds
                );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(jwttoken);
            var refreshToken = GenerateRefreshToken();

                var token = new RefreshTokenRequest
                {
                Token=refreshToken,
                UserId=userRequest.UserId,
                ExpiresDate= DateTime.UtcNow.AddMinutes(Convert.ToInt32(_jwtSettings.RefreshTokenExpirationDays))
                };

            await _UserServiceRepository.SaveRefreshTokenAsync(token);

            return new TokenResponse
            {
                StatusCode ="0",
                StatusMessage="Succes",

                    Data = new List<userApiResponse>
                    {
                    new userApiResponse
                    {
                    Token = accessToken,
                    RefreshToken = refreshToken
                    // AccessTokenExpiration = DateTime.UtcNow.AddMinutes(15),
                    // RefreshTokenExpiration = DateTime.UtcNow.AddDays(7)
                    }
                    }
            };
        }

        
        public string GenerateRefreshToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var randomNumber = new byte[64];
                rng.GetBytes(randomNumber); // ✅ Correct usage
                return Convert.ToBase64String(randomNumber);
            }

        }


    }
}
