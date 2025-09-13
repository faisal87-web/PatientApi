using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using PatientApi.Contracts.Requests;


namespace PatientApi.Application.Features.Patients.RegisterByNo;


public sealed class RegisterPatientByNoValidator : AbstractValidator<RegisterPatientRequest>
{
    public RegisterPatientByNoValidator()
    {
        RuleFor(x => x.NoInternational).NotEmpty();
        RuleFor(x => x.Age).InclusiveBetween(0, 130).When(x => x.Age.HasValue);
        RuleFor(x => x.Weight).GreaterThan(0).When(x => x.Weight.HasValue);
        RuleFor(x => x.Height).GreaterThan(0).When(x => x.Height.HasValue);
    }
}
