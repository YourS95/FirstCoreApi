using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_Application.DTOs
{
    public class TokenResponse
    {
        public string StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public List<userApiResponse> Data { get; set; }
     
    }
    public class userApiResponse
    {
        public string? Token { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        //public DateTime AccessTokenExpiration { get; set; }
        //public DateTime RefreshTokenExpiration { get; set; }
    }
}
