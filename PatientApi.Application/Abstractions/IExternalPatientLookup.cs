using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PatientApi.Domain.Entities;


namespace PatientApi.Application.Abstractions;


public interface IExternalPatientLookup
{
    /// <summary>
    /// Returns a patient from the external/other database if present; otherwise null.
    /// </summary>
    Task<Patient?> GetByNoAsync(string noInternational, CancellationToken ct);
}
