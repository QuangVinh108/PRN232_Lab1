using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

namespace PRN232.Lab1.ApiGateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure Serilog
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateLogger();

            builder.Host.UseSerilog();

            // JWT Authentication Configuration
            var jwtSettings = builder.Configuration.GetSection("Jwt");
            var secretKey = jwtSettings["Secret"] ?? "YourSuperSecretKeyAtLeast32Characters!";
            
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"] ?? "PRN232Lab2",
                    ValidAudience = jwtSettings["Audience"] ?? "PRN232Lab2Client",
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AuthPolicy", policy =>
                {
                    policy.RequireAuthenticatedUser();
                });
            });

            // Add YARP
            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

            var app = builder.Build();

            // Custom Request Logging Middleware using ILogger
            app.Use(async (context, next) =>
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                var requestPath = context.Request.Path;
                var requestMethod = context.Request.Method;

                try
                {
                    await next();
                }
                finally
                {
                    stopwatch.Stop();
                    var statusCode = context.Response.StatusCode;
                    var executionTimeMs = stopwatch.ElapsedMilliseconds;

                    Log.Information(
                        "Gateway HTTP {Method} {Path} responded {StatusCode} in {Elapsed} ms",
                        requestMethod,
                        requestPath,
                        statusCode,
                        executionTimeMs
                    );
                }
            });

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapReverseProxy();

            app.Run();
        }
    }
}
