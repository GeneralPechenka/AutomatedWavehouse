
using Domain.Interfaces;
using Infrastructure.EF.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<Infrastructure.EF.AppDbContext>(
                    options => options.UseNpgsql(builder.Configuration
                      .GetConnectionString("PostgresConnection"))
                      .LogTo(Console.WriteLine, LogLevel.Warning));          
            
            builder.Services.AddScoped<IResourceRepository, ResourceRepository>();
            builder.Services.AddScoped<IMeasureUnitRepository, MeasureUnitRepository>();
            builder.Services.AddScoped<IReceiptResourceRepository, ReceiptResourceRepository>();
            builder.Services.AddScoped<IReceiptDocumentRepository, ReceiptDocumentRepository>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();
            app.Use((context, next) =>
            {
                context.Response.Headers.Add("Access-Control-Allow-Origin", "*");
                context.Response.Headers.Add("Access-Control-Allow-Methods", "*");
                context.Response.Headers.Add("Access-Control-Allow-Headers", "*");
                return next();
            });

            app.UseCors("AllowAll");
            app.UseRouting();
            // ¬ключить CORS middleware

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
           
            app.Run();
        }
    }
}
