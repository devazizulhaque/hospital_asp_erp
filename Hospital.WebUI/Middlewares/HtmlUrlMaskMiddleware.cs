using Hospital.Application.Services.Contracts;
using System.Text.RegularExpressions;

namespace Hospital.WebUI.Middlewares
{
    public class HtmlUrlMaskMiddleware
    {
        private readonly RequestDelegate _next;

        public HtmlUrlMaskMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUrlMaskService urlMaskService)
        {
            var originalBody = context.Response.Body;
            using var newBody = new MemoryStream();
            context.Response.Body = newBody;

            await _next(context);

            newBody.Seek(0, SeekOrigin.Begin);
            string html = new StreamReader(newBody).ReadToEnd();

            if (context.Response.ContentType != null && context.Response.ContentType.Contains("text/html"))
            {
                // Mask all <a href="/..."> links, ignore static files
                html = Regex.Replace(html, "<a\\s+[^>]*href=\"(/[^\"#?]+)\"",
                    match =>
                    {
                        var originalUrl = match.Groups[1].Value;

                        if (originalUrl.StartsWith("/css") || originalUrl.StartsWith("/js") || originalUrl.StartsWith("/lib"))
                            return match.Value;

                        var masked = urlMaskService.Mask(originalUrl);
                        return match.Value.Replace(originalUrl, "/" + masked);
                    }, RegexOptions.IgnoreCase);

                context.Response.Body = originalBody;
                await context.Response.WriteAsync(html);
            }
            else
            {
                newBody.Seek(0, SeekOrigin.Begin);
                context.Response.Body = originalBody;
                await newBody.CopyToAsync(context.Response.Body);
            }
        }
    }

}
