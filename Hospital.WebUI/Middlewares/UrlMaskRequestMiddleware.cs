using Hospital.Application.Services.Contracts;

namespace Hospital.WebUI.Middlewares
{
    public class UrlMaskRequestMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task InvokeAsync(HttpContext context, IUrlMaskService urlMaskService)
        {
            var path = context.Request.Path.Value.TrimStart('/');
            if (!string.IsNullOrEmpty(path))
            {
                try
                {
                    var original = urlMaskService.Unmask(path);
                    if (!string.IsNullOrEmpty(original))
                        context.Request.Path = original;
                }
                catch
                {
                    // Ignore if unmask fails (invalid URL)
                }
            }

            await _next(context);
        }
    }
}
