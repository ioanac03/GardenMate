using Microsoft.EntityFrameworkCore;
using SP2026.Business.Services;
using SP2026.Business.Services.Interfaces;
using SP2026.Infrastructure;
using SP2026.Infrastructure.Repositories;
using SP2026.Infrastructure.Repositories.Interfaces;
using SP2026.WebApi.Middleware;
using Serilog;
using Microsoft.AspNetCore.OData;
using SP2026.Business.Validations;
using FluentValidation;
using SP2026.Business.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        Log.Logger = new LoggerConfiguration()
        .WriteTo.Console()
        .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
        .CreateLogger();

        builder.Services.AddControllers()
            .AddOData(options => options
                .Select()
                .Filter()
                .OrderBy()
                .Count()
                .SetMaxTop(100));


        builder.Services.AddControllers().AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter())); 
        // Pentru a putea face ca utilizatorul sa aleaga doar din elementele din Enum, trebuia adaugata la controllere aceasta optiune
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddHttpContextAccessor();

        builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        builder.Services.AddScoped<ITipRepository, TipRepository>();
        builder.Services.AddScoped<IRefreshHashTokenRepository, RefreshHashTokenRepository>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<ICommentService, CommentService>();
        builder.Services.AddScoped<ITipService, TipService>();
        builder.Services.AddScoped<IAuthService, AuthService>();

        builder.Services.AddScoped<IFileService, FileService>();
        builder.Services.AddScoped<IImageService, ImageService>();
        builder.Services.AddScoped<IPlantService, PlantService>();
        builder.Services.AddScoped<IValidator<UserCreateModel>, UserCreateValidator>();
        builder.Services.AddScoped<IValidator<TipCreateModel>, TipCreateValidator>();
        builder.Services.AddScoped<IValidator<ImageModel>, ImageValidator>();
        builder.Services.AddScoped<IValidator<CommentCreateModel>, CommentCreateValidator>();
        builder.Services.AddScoped<IValidator<PlantCreateModel>, PlantCreateModelValidator>();

        // Pentru a putea face ca utilizatorul sa aleaga doar din elementele din Enum.
        builder.Services.AddSwaggerGen(options =>
        {
            options.UseInlineDefinitionsForEnums();
        });

        builder.Services.AddDbContext<MyDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                };
            });

        builder.Services.AddAuthorization();

        builder.Host.UseSerilog();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<ErrorHandler>();

        app.UseStaticFiles();

        app.UseHttpsRedirection();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}