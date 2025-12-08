using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Hospital.Application.Services.Implementation
{
    public class PdfService : IPdfService
    {
        public PdfDto ReadPdf(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                throw new FileNotFoundException("PDF file not found.", filePath);
            }

            var sb = new StringBuilder();
            int totalPages = 0;

            using (var reader = new PdfReader(filePath))
            using (var pdf = new PdfDocument(reader))
            {
                totalPages = pdf.GetNumberOfPages();

                for (int i = 1; i <= totalPages; i++)
                {
                    string pageText = PdfTextExtractor.GetTextFromPage(pdf.GetPage(i));
                    sb.AppendLine(pageText);
                }
            }

            return new PdfDto
            {
                FileName = Path.GetFileName(filePath),
                ExtractedText = sb.ToString(),
                TotalPages = totalPages
            };
        }
    }
}
