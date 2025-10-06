namespace MedxStudio.Security
{
    
    
        public class SecurityHeadersMiddleware
        {
            private readonly RequestDelegate _next;

            public SecurityHeadersMiddleware(RequestDelegate next)
            {
                _next = next;
            }

            public async Task InvokeAsync(HttpContext context)
            {
                // Add security headers
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
                context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

                // Content Security Policy
                context.Response.Headers["Content-Security-Policy"] = "default-src 'self'; " +
                        "script-src 'self' 'unsafe-inline' cdn.jsdelivr.net cdnjs.cloudflare.com; " +
                        "style-src 'self' 'unsafe-inline' cdn.jsdelivr.net; " +
                        "img-src 'self' data:; " +
                        "font-src 'self' cdn.jsdelivr.net;";

                await _next(context);
            }
        }
    

}

