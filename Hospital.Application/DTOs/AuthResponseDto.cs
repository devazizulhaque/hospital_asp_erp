using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = "";
        public string UserId { get; set; } = "";
        public string Email { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Succeeded { get; set; } = "true";
        public string Message { get; set; } = "Login Successful";
        public AuthResponseDto()
        {
            Errors = new object();
        }
        public AuthResponseDto(string message, string succeeded)
        {
            Message = message;
            Succeeded = succeeded;
            Errors = new object();
        }
        public string Error { get; set; } = "";
        public object Errors { get; set; }
    }
}
