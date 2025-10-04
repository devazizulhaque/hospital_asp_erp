using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Utilities
{
    public static class MaskGenerator
    {
        public static string GenerateGuidMask()
        {
            return "/" + Guid.NewGuid().ToString("N");
        }

        public static string GenerateUrlSafeMask(int length = 32)
        {
            var bytes = RandomNumberGenerator.GetBytes(24);
            var base64 = Convert.ToBase64String(bytes);
            var urlSafe = base64.Replace("+", "-").Replace("/", "_").Replace("=", "");
            if (urlSafe.Length <= length) return "/" + urlSafe;
            return "/" + urlSafe.Substring(0, length);
        }
    }
}
