using Hospital.Application.Services.Contracts;
using System.Text;

namespace Hospital.Application.Services.Implementation
{
    public class UrlMaskService : IUrlMaskService
    {
        public string Mask(string originalUrl)
        {
            // Implement your masking logic
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(originalUrl));
        }

        public string Unmask(string maskedUrl)
        {
            // Implement your unmasking logic
            try
            {
                var bytes = Convert.FromBase64String(maskedUrl);
                return Encoding.UTF8.GetString(bytes);
            }
            catch
            {
                return maskedUrl; // fallback if invalid
            }
        }
    }
}
