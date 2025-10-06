using MedxStudio.Data;
using MedxStudio.Models;
using System.Security.Claims;

namespace MedxStudio.MIDDLERWARE
{
    
    
        public class AuditMiddleware
        {
            private readonly RequestDelegate _next;
            private readonly IServiceScopeFactory _scopeFactory;

            public AuditMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
            {
                _next = next;
                _scopeFactory = scopeFactory;
            }

            public async Task InvokeAsync(HttpContext context)
            {
                // Log user actions for audit trail
                if (context.User.Identity.IsAuthenticated &&
                    context.Request.Method != "GET")
                {
                    using var scope = _scopeFactory.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<HospitalContext>();

                    var auditLog = new AuditLog
                    {
                        UserID = int.Parse(context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0"),
                        Action = context.Request.Method,
                        TableName = context.Request.Path,
                        Timestamp = DateTime.Now,
                        IPAddress = context.Connection.RemoteIpAddress?.ToString()
                    };

                    // Note: In a real implementation, you'd capture before/after values
                    // This is a simplified version
                }

                await _next(context);
            }
        }
}
