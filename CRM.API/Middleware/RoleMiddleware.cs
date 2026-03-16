using CRM.API.Data;
using System;
using System.Security.Claims;

namespace CRM.API.Middleware
{
    public class RoleMiddleware
    {
        private readonly RequestDelegate _next;

        public RoleMiddleware(RequestDelegate next)
        {
            this._next = next;
        }
        public async Task InvokeAsync(HttpContext context, CRMDbContext db)
        {

            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim =
                    context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                var roleClaim =
                    context.User.FindFirst(ClaimTypes.Role)?.Value;

                if (userIdClaim != null)
                {
                    int userId = int.Parse(userIdClaim);

                    var user = await db.Users.FindAsync(userId);


                    if (user == null || user.Role != roleClaim)
                    {
                        context.Response.StatusCode = 401;

                        await context.Response.WriteAsync(
                            "Role changed. Please login again."
                        );

                        return;
                    }
                }
            }
            await _next(context);
        }

    }
      
}
