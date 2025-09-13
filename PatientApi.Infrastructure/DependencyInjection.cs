using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PatientApi.Application.Abstractions;
using PatientApi.Infrastructure.External;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PatientApi.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var legacyConn = configuration.GetConnectionString("LegacyDb")
            ?? throw new InvalidOperationException("Connection string 'LegacyDb' not found.");


            services.AddDbContext<LegacyDbContext>(o => o.UseSqlServer(legacyConn));


            services.AddScoped<IExternalPatientLookup, ExternalPatientLookupService>();
            return services;
        }
    }
}
