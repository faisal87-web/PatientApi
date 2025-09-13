using Middleman;
using PatientApi.Contracts.Responses;

namespace PatientApi.Application.Features.Patients.GetAll;

public sealed record GetAllPatientsQuery() : IRequest<List<PatientResponse>>;
