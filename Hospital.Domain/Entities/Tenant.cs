using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class Tenant
    {
        public string Id { get; set; } = "";
        public string TenantUsername { get; set; } = "";
        public string HospitalName { get; set; } = "";
        public string? Data { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
