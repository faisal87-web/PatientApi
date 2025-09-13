using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientApi.Contracts.Requests
{
 public sealed record RegisterPatientRequest(
 string NoInternational,
 string? Name,
 string? Phone,
 string? Place,
 int? Age,
 decimal? Weight,
 decimal? Height,
 string? AdditionalInfo
 );
}
