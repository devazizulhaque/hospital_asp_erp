using Hospital.Application.Services.Contracts;
using Microsoft.AspNetCore.Http;
using System;

namespace Hospital.WebUI.Middlewares
{
    public class RedirectMaskMiddleware : IMiddleware
    {
        private readonly IUrlMaskService _urlMaskService;

        public RedirectMaskMiddleware(IUrlMaskService urlMaskService)
        {
            _urlMaskService = urlMaskService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await next(context);

            // Only process redirects
            if (context.Response.StatusCode >= 300 && context.Response.StatusCode < 400)
            {
                if (context.Response.Headers.ContainsKey("Location"))
                {
                    var location = context.Response.Headers["Location"].ToString();

                    // Only mask relative URLs
                    if (Uri.TryCreate(location, UriKind.Relative, out var relativeUri))
                    {
                        var masked = _urlMaskService.Mask(relativeUri.ToString()).TrimStart('/');
                        context.Response.Headers["Location"] = "/" + masked;
                    }
                }
            }
        }
    }
}
