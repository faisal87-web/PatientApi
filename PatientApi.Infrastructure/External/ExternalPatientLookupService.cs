using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientApi.Application.Abstractions;
using PatientApi.Domain.Entities;
using PatientApi.Infrastructure.External;
namespace PatientApi.Infrastructure.External
{
    public sealed class ExternalPatientLookupService : IExternalPatientLookup
    {
        private readonly LegacyDbContext _legacy;


        public ExternalPatientLookupService(LegacyDbContext legacy) => _legacy = legacy;


        public async Task<Patient?> GetByNoAsync(string noInternational, CancellationToken ct)
        {
            var lp = await _legacy.Patients.AsNoTracking()
            .FirstOrDefaultAsync(x => x.NoInternational == noInternational, ct);


            if (lp is null) return null;


            // Map Legacy -> Domain
            return new Patient
            {
                NoInternational = lp.NoInternational,
                Name = lp.Name,
                Phone = lp.Phone,
                Place = lp.Place,
                Age = lp.Age,
                Weight = lp.Weight,
                Height = lp.Height,
                AdditionalInfo = lp.AdditionalInfo
            };
        }
    }
}
