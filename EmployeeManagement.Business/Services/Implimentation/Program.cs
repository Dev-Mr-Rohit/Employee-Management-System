
using EmployeeManagement.Business.AutoMapper;
using EmployeeManagement.Business.Fluent_Vilidation;
using EmployeeManagement.Business.Services.Implimentation;
using EmployeeManagement.Business.Services.Interface;
using EmployeeManagement.Data.Dbcontex;
using EmployeeManagement.Data.Repository.Implimentasion;
using EmployeeManagement.Data.Repository.Interface;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddAutoMapper(typeof(MappingProfile));

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
     
            builder.Services.AddDbContext<EmployeeDbcontex>(options =>
              options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeManagement")));

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<EmployeeCreateDtoValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<EmployeeUpdateDtoValidator>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }

   
}
