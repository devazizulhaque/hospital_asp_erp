using Hospital.Application.Services.Contracts;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Services.Implementation
{
    public class UrlMaskService : IUrlMaskService
    {
        public string Mask(string originalUrl)
        {
            var bytes = Encoding.UTF8.GetBytes(originalUrl);
            var base64 = Convert.ToBase64String(bytes);
            return base64.Replace("+", "-").Replace("/", "_").TrimEnd('=');
        }

        // Decode masked URL back to original
        public string Unmask(string maskedUrl)
        {
            var base64 = maskedUrl.Replace("-", "+").Replace("_", "/");
            switch (maskedUrl.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            var bytes = Convert.FromBase64String(base64);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
