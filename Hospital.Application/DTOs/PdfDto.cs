using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.DTOs
{
    public class PdfDto
    {
        public string name { get; set; } = "";
        public IFormFile PdfFile { get; set; } = null!;
        public string FileName { get; set; } = "";
        public string ExtractedText { get; set; } = "";
        public string Content { get; set; } = "";
        public int TotalPages { get; set; } = 0;
    }
}
