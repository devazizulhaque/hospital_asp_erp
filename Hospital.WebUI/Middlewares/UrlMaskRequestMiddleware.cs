using Hospital.Application.Services.Contracts;
using Microsoft.AspNetCore.Http;
using System;

namespace Hospital.WebUI.Middlewares
{
    public class UrlMaskRequestMiddleware : IMiddleware
    {
        private readonly IUrlMaskService _urlMaskService;

        public UrlMaskRequestMiddleware(IUrlMaskService urlMaskService)
        {
            _urlMaskService = urlMaskService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var path = context.Request.Path.Value?.TrimStart('/');
            if (!string.IsNullOrEmpty(path))
            {
                try
                {
                    var original = _urlMaskService.Unmask(path);
                    if (!string.IsNullOrEmpty(original))
                        context.Request.Path = original;
                }
                catch { }
            }

            await next(context);
        }
    }
}
