using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace API_Application.DTOs
{
    public class UserRequest
    {
        public string UserId { get; set; } 
        public string Password { get; set; }
        public string RefreshToken { get; set; }

        [JsonExtensionData]
        public Dictionary<string, JsonElement> ExtraParams { get; set; } = new();
    }

}
