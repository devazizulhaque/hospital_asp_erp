using AutoMapper;
using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Hospital.WebUI.Models; // PdfFile entity namespace
using System.IO;
using System.Threading.Tasks;

namespace Hospital.WebUI.Controllers
{
    public class PdfController : Controller
    {
        private readonly IPdfService _pdfService;

        public PdfController(IPdfService pdfService)
        {
            _pdfService = pdfService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PdfDto dto)
        {
            if (dto.PdfFile == null || dto.PdfFile.Length == 0)
            {
                ModelState.AddModelError("", "Please upload a PDF file.");
                return View();
            }

            // Save temp file
            string tempFilePath = Path.Combine(Path.GetTempPath(), dto.PdfFile.FileName);
            using (var stream = new FileStream(tempFilePath, FileMode.Create))
            {
                await dto.PdfFile.CopyToAsync(stream);
            }

            try
            {
                // Extract text from PDF
                PdfDto extracted = _pdfService.ReadPdf(tempFilePath);

                // Save to database
                var pdfEntity = new PdfDto
                {
                    FileName = extracted.FileName,
                    ExtractedText = extracted.ExtractedText,
                    TotalPages = extracted.TotalPages
                };

            }
            finally
            {
                // Optional: delete temp file
                if (System.IO.File.Exists(tempFilePath))
                    System.IO.File.Delete(tempFilePath);
            }

            TempData["SuccessMessage"] = "PDF uploaded and saved successfully!";
            return RedirectToAction("Index");
        }
    }
}
