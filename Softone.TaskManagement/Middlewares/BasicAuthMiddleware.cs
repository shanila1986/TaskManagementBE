using Microsoft.EntityFrameworkCore;
using Softone.TaskManagement.DataAccess;
using System.Net;
using System.Text;
using BCrypt.Net;

namespace Softone.TaskManagement.Middlewares
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public BasicAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, TaskManagementDbContext db)
        {
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                context.Response.Headers.Add("WWW-Authenticate", "Basic");
                await context.Response.WriteAsync("Authorization header missing");
                return;
            }

            var authHeader = context.Request.Headers["Authorization"].ToString();
            if (!authHeader.StartsWith("Basic "))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("Invalid authorization scheme");
                return;
            }

            var encoded = authHeader.Substring("Basic ".Length).Trim();
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            var parts = decoded.Split(':', 2);

            if (parts.Length != 2)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("Invalid authorization format");
                return;
            }

            var username = parts[0];
            var password = parts[1];
            
            
            //var hash = BCrypt.Net.BCrypt.HashPassword(password);
            //Console.WriteLine(hash);

            // Check database for user
            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);

            
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("Invalid username or password");
                return;
            }

            
            context.Items["User"] = user;

            await _next(context);
        }
    }
}
