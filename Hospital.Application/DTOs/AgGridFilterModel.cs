using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.DTOs
{
    public class AgGridFilterModel
    {
        public string? Type { get; set; } = "contains"; // contains, equals, startsWith, endsWith
        public string? Filter { get; set; }
    }
}
