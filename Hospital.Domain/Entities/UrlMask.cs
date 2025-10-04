using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Domain.Entities
{
    public class UrlMask
    {
        public int Id { get; set; }
        public int ParentId { get; set; } = 0;
        public string Mask { get; set; } = null!;
        public string OriginalUrl { get; set; } = null!;
        public int orders { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
    }
}
