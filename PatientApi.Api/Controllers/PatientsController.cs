using Microsoft.AspNetCore.Mvc;
using Middleman;
using PatientApi.Application.Features.Patients.GetAll;
using PatientApi.Application.Features.Patients.RegisterByNo;
using PatientApi.Contracts.Requests;
using PatientApi.Contracts.Responses;
using System.ComponentModel.DataAnnotations;

namespace PatientApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]


public sealed class PatientsController : ControllerBase
{
    private readonly IRequestSender _sender;

    public PatientsController(IRequestSender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<PatientResponse>>> GetAll(CancellationToken ct)
    {
        var result = await _sender.Send(new GetAllPatientsQuery(), ct);
        return Ok(result);
    }



    [HttpPost("register-by-no")]
    [ProducesResponseType(typeof(PatientResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterByNo([FromBody] RegisterPatientRequest request, CancellationToken ct)
    {    
        try
        {
            var result = await _sender.Send(new RegisterPatientByNoCommand(request), ct);
            return Ok(result);
        }
        catch (Middleman.ValidationException vex)
        {
            return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["ValidationErrors"] = new[] { vex.Message }
            }));
        }
    }

   

    }
