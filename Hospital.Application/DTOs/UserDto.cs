using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.DTOs
{
    public class UserDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";

        public string? City { get; set; }
        public string? Designation { get; set; }
        public string? RegionCode { get; set; }
        public bool IsSuperAdminDefault { get; set; }
        public bool IsAdminDefault { get; set; }
        public string? Qualification { get; set; }
        public string? BloodGroup { get; set; }
        public DateTime? Dob { get; set; }
        public string HospitalName { get; set; } = "";
        public string? TenantId { get; set; }
        public string? FacebookUrl { get; set; }
        public string? TwitterUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? LinkedInUrl { get; set; }
        public string Language { get; set; } = "en";
        public string ThemeMode { get; set; } = "0";
        public bool Status { get; set; } = true;
        public long? HospitalTypeId { get; set; }

        // Role assignment
        public string? Role { get; set; }
    }
}