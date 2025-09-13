using Middleman;
using PatientApi.Application.Abstractions;
using PatientApi.Contracts.Responses;

namespace PatientApi.Application.Features.Patients.GetAll;

public sealed class GetAllPatientsHandler
    : IRequestHandler<GetAllPatientsQuery, List<PatientResponse>>
{
    private readonly IPatientRepository _repo;
    public GetAllPatientsHandler(IPatientRepository repo) => _repo = repo;

    public async Task<List<PatientResponse>> Handle(GetAllPatientsQuery request, CancellationToken ct)
    {
        var patients = await _repo.GetAllAsync(ct);
        return patients.Select(p => new PatientResponse(
            NoInternational: p.NoInternational,
            Name: p.Name,
            Phone: p.Phone,
            Place: p.Place,
            Age: p.Age,
            Weight: p.Weight,
            Height: p.Height,
            AdditionalInfo: p.AdditionalInfo,
            WasCreated: true,          // adjust if you have a field to infer this
            Source: "Local"        // adjust if you have a field to infer this
        )).ToList();
    }
}
