using Middleman;
using FluentValidation;
using PatientApi.Application.Abstractions;
using PatientApi.Contracts.Responses;
using PatientApi.Domain.Entities;

namespace PatientApi.Application.Features.Patients.RegisterByNo;

public sealed class RegisterPatientByNoHandler
    : IRequestHandler<RegisterPatientByNoCommand, PatientResponse>
{
    private readonly IPatientRepository _patients;
    private readonly IExternalPatientLookup _external;
    private static readonly RegisterPatientByNoValidator _validator = new();

    public RegisterPatientByNoHandler(IPatientRepository patients, IExternalPatientLookup external)
    {
        _patients = patients;
        _external = external;
    }

    public async Task<PatientResponse> Handle(RegisterPatientByNoCommand request, CancellationToken ct)
    {
        var req = request.Request;

        var validation = await _validator.ValidateAsync(req, ct);
        if (!validation.IsValid)
            throw new FluentValidation.ValidationException(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var ext = await _external.GetByNoAsync(req.NoInternational, ct);
        if (ext is not null)
            return new(ext.NoInternational, ext.Name, ext.Phone, ext.Place, ext.Age, ext.Weight, ext.Height, ext.AdditionalInfo, false, "External");

        var local = await _patients.GetByNoAsync(req.NoInternational, ct);
        if (local is not null)
            return new(local.NoInternational, local.Name, local.Phone, local.Place, local.Age, local.Weight, local.Height, local.AdditionalInfo, false, "Local");

        var p = new Patient
        {
            NoInternational = req.NoInternational,
            Name = req.Name,
            Phone = req.Phone,
            Place = req.Place,
            Age = req.Age,
            Weight = req.Weight,
            Height = req.Height,
            AdditionalInfo = req.AdditionalInfo
        };
        await _patients.AddAsync(p, ct);
        await _patients.SaveChangesAsync(ct);

        return new(p.NoInternational, p.Name, p.Phone, p.Place, p.Age, p.Weight, p.Height, p.AdditionalInfo, true, "Local");
    }
}
