
using FinalProject.Interfaces;
using FinalProject.Repository;
using FinalProject.Services;
using FinalProject.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace FinalProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<Model.SystemContext>(
                (option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")))
                );

            builder.Services.AddScoped(typeof(InterfacesRepo<>), typeof(ImplememtationRepo<>));
            builder.Services.AddScoped<InterfaceUnitOfWork, ImplementationUnitOfWork>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IEventServices, EventServices>();
            builder.Services.AddScoped<ISessionServices, SessionServices>();
            builder.Services.AddScoped<IRegisteService, RegistService>();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(options =>
        {
           options.TokenValidationParameters = new TokenValidationParameters
           {
               ValidateIssuerSigningKey = true,
        
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("IEEE Final Project Secret Key for SmartEvent Hub")),
                  ValidateIssuer = false,
                ValidateAudience = false
           };
        });
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "IEEE Final Project Secret Key for SmartEvent Hub"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                {
                     new OpenApiSecurityScheme
                     { 
                       Reference = new OpenApiReference
                       {        
                         Type = ReferenceType.SecurityScheme, Id = "Bearer"
                       }
                     },
                          new string[] {}
                }
                });
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
