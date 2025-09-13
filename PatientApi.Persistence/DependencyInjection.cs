using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PatientApi.Application.Abstractions;
using PatientApi.Persistence.Repositories;


namespace PatientApi.Persistence;


public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AppDb")
        ?? throw new InvalidOperationException("Connection string 'AppDb' not found.");


        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));


        services.AddScoped<IPatientRepository, PatientRepository>();


        return services;
    }
}
