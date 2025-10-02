using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API_Application.DTOs
{
    public class UserResponse
    {
        public string StatusCode { get; set; }
        public string StatusMessage { get; set; }
    }
}
