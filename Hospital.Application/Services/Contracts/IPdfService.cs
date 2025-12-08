using Hospital.Application.DTOs;

namespace Hospital.Application.Services.Contracts
{
    public interface IPdfService
    {
        PdfDto ReadPdf(string filePath);
    }
}
