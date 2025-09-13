using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatientApi.Domain.Entities;


namespace PatientApi.Application.Abstractions;


public interface IPatientRepository
{
    Task<Patient?> GetByNoAsync(string noInternational, CancellationToken ct);
    Task AddAsync(Patient patient, CancellationToken ct);
    Task<int> SaveChangesAsync(CancellationToken ct);
    Task<List<Patient>> GetAllAsync(CancellationToken ct = default);

}
