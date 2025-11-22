using Hospital.Application.Services.Contracts;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Hospital.WebUI.Middlewares
{
    public class HtmlUrlMaskMiddleware : IMiddleware
    {
        private readonly IUrlMaskService _urlMaskService;

        public HtmlUrlMaskMiddleware(IUrlMaskService urlMaskService)
        {
            _urlMaskService = urlMaskService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var originalBodyStream = context.Response.Body;
            await using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await next(context);

            context.Response.Body = originalBodyStream;

            if (!string.IsNullOrEmpty(context.Response.ContentType) &&
                context.Response.ContentType.Contains("text/html", StringComparison.OrdinalIgnoreCase))
            {
                responseBody.Seek(0, SeekOrigin.Begin);
                var html = await new StreamReader(responseBody).ReadToEndAsync();

                html = Regex.Replace(html, "<a\\s+[^>]*href=\"(/[^\"#?]+)\"",
                    match =>
                    {
                        var originalUrl = match.Groups[1].Value;

                        // Skip static files & authentication
                        if (originalUrl.StartsWith("/css") ||
                            originalUrl.StartsWith("/js") ||
                            originalUrl.StartsWith("/lib") ||
                            originalUrl.StartsWith("/img") ||
                            originalUrl.StartsWith("/Account", StringComparison.OrdinalIgnoreCase))
                            return match.Value;

                        var masked = _urlMaskService.Mask(originalUrl).TrimStart('/');
                        return match.Value.Replace(originalUrl, "/" + masked);
                    }, RegexOptions.IgnoreCase);

                context.Response.ContentLength = Encoding.UTF8.GetByteCount(html);
                await context.Response.WriteAsync(html);
            }
            else
            {
                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
    }
}
