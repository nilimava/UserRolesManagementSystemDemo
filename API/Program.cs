
using API.Middleware;
using DataAccess;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Services;
using Shared;
using System.Text;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add environment variables as configuration source
            //Now .NET will merge appsettings.json + environment variables.
            builder.Configuration.AddEnvironmentVariables();
           
            // =======================
            // 1️ Configure Serilog
           

            var seqApiKey = Environment.GetEnvironmentVariable("EMS_SEQ_API_KEY");

            if (string.IsNullOrWhiteSpace(seqApiKey))
            {
                Log.Warning("Seq API key missing. Logging will continue without Seq.");
            }
            else
            {
                Log.Information("Seq API key loaded successfully.");
            }

             Log.Logger = new LoggerConfiguration()
                      .ReadFrom.Configuration(builder.Configuration)
                      .WriteTo.Seq(
                          serverUrl: "http://localhost:5341",
                          apiKey: seqApiKey
                      )
                      .CreateLogger();
            builder.Host.UseSerilog();

       
            // =======================
            // 2️ Configure DbContext
            // =======================
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration
                .GetConnectionString("DefaultConnection")));

            // =======================
            // 3 Configure Repositories
            // =======================
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IRoleRepository, RoleRepository>();

            // =======================
            // 4️  Configure Services
            // =======================
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

            // =======================
            // 5️ Configure JWT Authentication
            // =======================


         
            //fetch jwt key 

            var jwtKey = builder.Configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
            {
                throw new Exception("JWT key is missing or too short (min 32 chars)");
            }


            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

           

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

                    //ValidIssuer = jwtSettings["Issuer"],
                    //ValidAudience = jwtSettings["Audience"],
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
                };
            });

            builder.Services.AddAuthorization();

            // =======================
            // 6️ Add Controllers & Swagger
            // =======================
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // =======================
            // 7️ Middleware Pipeline
            // =======================
            app.UseSerilogRequestLogging(); // Logs all HTTP requests

            //If any exception occurs,
            //it is automatically logged by Serilog via ExceptionLoggingMiddleware.
            app.UseMiddleware<ExceptionLoggingMiddleware>(); // Global exception logging
                                                             // (catches all unhandled exceptions)

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // =======================
            // 8️ Run App
            // =======================
            app.Run();
        }
    }
}
