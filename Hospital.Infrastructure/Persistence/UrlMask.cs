using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Infrastructure.Persistence
{
    public class UrlMask
    {
        public int Id { get; set; }
        public string OriginalUrl { get; set; }
        public string MaskedUrl { get; set; }
    }
}
