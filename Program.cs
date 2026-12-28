
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using RestaurantBookingAPI.Data;
using RestaurantBookingAPI.IRepository;
using RestaurantBookingAPI.IServices;
using RestaurantBookingAPI.Middleware;
using RestaurantBookingAPI.Repositories;
using RestaurantBookingAPI.Security;
using RestaurantBookingAPI.Services;
using RestaurantBookingAPI.Validation;
using System.Text;

namespace RestaurantBookingAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Read the OpenRouter API key from the application's configuration.
            // The key is stored securely in .NET User Secrets during development.
            var openRouterApiKey = builder.Configuration["OpenRouter:ApiKey"];

            // Check whether the API key is configured without exposing its actual value.
            // This helps verify that the application can access the API key securely.
            Console.WriteLine(
                $"OpenRouter API Key Configured: {!string.IsNullOrWhiteSpace(openRouterApiKey)}"
            );


            // Configure maximum HTTP request body size for image uploads.
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Limits.MaxRequestBodySize = 10 * 1024 * 1024; // 10 MB
            });

            // Configure multipart form data limits.
            builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(
                options =>
                {
                    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10 MB
                });

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            // Security services
            builder.Services.AddScoped<PasswordService>();
            builder.Services.AddScoped<JwtService>();

            // Repository registrations
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IPasswordResetOtpRepository, PasswordResetOtpRepository>();

            builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();
            builder.Services.AddScoped<IBookingRepository, BookingRepository>();
            builder.Services.AddScoped<IRestaurantTableRepository, RestaurantTableRepository>();
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<IOperatingHourRepository, OperatingHourRepository>();


            // Legal Documents
            builder.Services.AddScoped<ILegalDocumentRepository, LegalDocumentRepository>();


            // review reply repository
            builder.Services.AddScoped<IRestaurantReviewReplyRepository,RestaurantReviewReplyRepository>();
            // User Legal Acceptances
            builder.Services.AddScoped<
                IUserLegalAcceptanceRepository,
                UserLegalAcceptanceRepository>();


            builder.Services.AddScoped<IRestaurantReviewRepository,RestaurantReviewRepository>();

            // Service registrations
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IRestaurantService, RestaurantService>();
            builder.Services.AddScoped<IRestaurantTableService, RestaurantTableService>();
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IOperatingHourService, OperatingHourService>();
            builder.Services.AddScoped<IEmailService, EmailService>();

            // Legal Document Service
            builder.Services.AddScoped<ILegalDocumentService, LegalDocumentService>();

            // Validators
            builder.Services.AddScoped<RestaurantValidator>();
            builder.Services.AddScoped<CustomerValidator>();
            builder.Services.AddScoped<RestaurantTableValidator>();
            builder.Services.AddScoped<BookingValidator>();
            builder.Services.AddScoped<OperatingHourValidator>();
            builder.Services.AddScoped<CheckAvailabilityValidator>();

            // Cuisine
            builder.Services.AddScoped<ICuisineRepository, CuisineRepository>();
            builder.Services.AddScoped<ICuisineService, CuisineService>();

            // Restaurant owner registration
            builder.Services.AddScoped<IRestaurantOwnerRegistrationRepository, RestaurantOwnerRegistrationRepository>();
            builder.Services.AddScoped<IRestaurantOwnerRegistrationService, RestaurantOwnerRegistrationService>();

            // Wishlist
            builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
            builder.Services.AddScoped<IWishlistService, WishlistService>();

            // Payment
            builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
            builder.Services.AddScoped<IPaymentService, PaymentService>();

            // Owner Dashboard
            builder.Services.AddScoped<IOwnerDashboardRepository, OwnerDashboardRepository>();
            builder.Services.AddScoped<IOwnerDashboardService, OwnerDashboardService>();

            // Image Storage Service
            builder.Services.AddScoped<IImageStorageService, ImageStorageService>();


            // Restaurant Media Repository
            builder.Services.AddScoped<IRestaurantMediaRepository, RestaurantMediaRepository>();


            // Restaurant Media Service
            builder.Services.AddScoped<IRestaurantMediaService, RestaurantMediaService>();

            builder.Services.AddScoped<IRestaurantReviewService,RestaurantReviewService>();

            // Restaurant Review Reply Service
            builder.Services.AddScoped<IRestaurantReviewReplyService,RestaurantReviewReplyService>();


            // JWT Authentication
            var jwtKey = builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key is missing.");

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],

                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtKey)
                        ),

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization();

            // CORS Configuration: environment-specific origins
            // Production (Render): https://dinevia.vercel.app (or Cors__AllowedOrigins env var)
            // Development (local): http://localhost:3000
            var configuredOrigins = new List<string>();
            var corsOriginsRaw = builder.Configuration["Cors:AllowedOrigins"];
            if (!string.IsNullOrWhiteSpace(corsOriginsRaw))
            {
                configuredOrigins.AddRange(
                    corsOriginsRaw
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(origin => origin.TrimEnd('/'))
                        .Where(origin => !string.IsNullOrWhiteSpace(origin)));
            }

            var corsOriginsSection = builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>();
            if (corsOriginsSection != null)
            {
                configuredOrigins.AddRange(
                    corsOriginsSection
                        .Select(origin => origin.Trim().TrimEnd('/'))
                        .Where(origin => !string.IsNullOrWhiteSpace(origin)));
            }

            if (configuredOrigins.Count == 0)
            {
                configuredOrigins.Add(
                    builder.Environment.IsDevelopment()
                        ? "http://localhost:3000"
                        : "https://dinevia.vercel.app");
            }

            var allowedOrigins = configuredOrigins
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AngularDevelopment", policy =>
                {
                    policy
                        .WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            // Controllers
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Swagger with JWT authorization
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition(
                    "Bearer",
                    new Microsoft.OpenApi.OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = Microsoft.OpenApi.ParameterLocation.Header,
                        Description = "Enter your JWT token here."
                    });

                options.AddSecurityRequirement(document =>
                    new Microsoft.OpenApi.OpenApiSecurityRequirement
                    {
                        {
                            new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                                "Bearer", document),
                            new List<string>()
                        }
                    });
            });

            builder.Services.AddHostedService<UserInactivityService>();


            // Register OpenRouter AI service with the dependency injection container.
            // HttpClient is managed by IHttpClientFactory.
            builder.Services.AddHttpClient<IOpenRouterAIService, OpenRouterAIService>();

            var app = builder.Build();

            // Global exception handling
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseHttpsRedirection();
            }

            app.UseStaticFiles();

            // Enable CORS before Authentication and Authorization
            app.UseCors("AngularDevelopment");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseMiddleware<UserActivityMiddleware>();

            // Lightweight root and liveness checks for Render probes and browser checks (no auth or DB dependency).
            app.MapMethods("/", new[] { "GET", "HEAD" }, () => Results.Ok(new
            {
                service = "RestaurantBookingAPI",
                status = "running",
                health = "/health"
            })).AllowAnonymous();

            app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
                .AllowAnonymous();

            app.MapControllers();

            app.Run();
        }
    }
}
