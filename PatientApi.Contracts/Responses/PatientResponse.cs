using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientApi.Contracts.Responses
{
    public sealed record PatientResponse(
    string NoInternational,
    string? Name,
    string? Phone,
    string? Place,
    int? Age,
    decimal? Weight,
    decimal? Height,
    string? AdditionalInfo,
    bool WasCreated,
    string Source // "External" or "Local"
    );
}
