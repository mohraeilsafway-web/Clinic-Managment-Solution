
using Clinic_Managment.Contexts;
using Clinic_Managment.Exceptions;
using Clinic_Managment.Profiles;
using Clinic_Managment.Repository.Classes;
using Clinic_Managment.Repository.Interfaces;
using Clinic_Managment.Services.Classes;
using Clinic_Managment.Services.interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Managment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            builder.Services.AddScoped(typeof(IGenaricRepository<>), typeof(GenaricRepository<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IPatientSevice, PatientSevice>();

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });
            

            builder.Services.AddDbContext<ClinicDBContext>(options =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();
            var app = builder.Build();
            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.

            app.UseExceptionHandler();
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
