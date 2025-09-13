using Middleman;
using PatientApi.Contracts.Requests;
using PatientApi.Contracts.Responses;

namespace PatientApi.Application.Features.Patients.RegisterByNo;

public sealed record RegisterPatientByNoCommand(RegisterPatientRequest Request)
    : IRequest<PatientResponse>;
