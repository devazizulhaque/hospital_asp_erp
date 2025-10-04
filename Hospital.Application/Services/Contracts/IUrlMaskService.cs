using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Services.Contracts
{
    public interface IUrlMaskService
    {
        string Mask(string originalUrl);
        string Unmask(string maskedUrl);
    }
}
