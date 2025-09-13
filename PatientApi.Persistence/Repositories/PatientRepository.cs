using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using PatientApi.Application.Abstractions;
using PatientApi.Domain.Entities;


namespace PatientApi.Persistence.Repositories;


public sealed class PatientRepository : IPatientRepository
{
    private readonly AppDbContext _db;


    public PatientRepository(AppDbContext db) => _db = db;


    public Task<Patient?> GetByNoAsync(string noInternational, CancellationToken ct)
    => _db.Patients.AsNoTracking().FirstOrDefaultAsync(x => x.NoInternational == noInternational, ct);


    public Task AddAsync(Patient patient, CancellationToken ct)
    {
        _db.Patients.Add(patient);
        return Task.CompletedTask;
    }


    public Task<int> SaveChangesAsync(CancellationToken ct) => _db.SaveChangesAsync(ct);

    public Task<List<Patient>> GetAllAsync(CancellationToken ct = default) =>
        _db.Patients.AsNoTracking().ToListAsync(ct);
}
