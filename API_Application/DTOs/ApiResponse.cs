using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API_Application.DTOs
{
    public class ApiResponse<T>
    {
        public string StatusCode { get; set; }
        public string StatusMessage { get; set; } = string.Empty;
        public T? Data { get; set; }    
    }
}
