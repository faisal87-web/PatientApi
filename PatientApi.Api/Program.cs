using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Middleman;
using PatientApi.Application.Features.Patients.GetAll;
using PatientApi.Application.Features.Patients.RegisterByNo;
using PatientApi.Contracts.Responses;
using PatientApi.Infrastructure;
using PatientApi.Persistence;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(o => o.SuppressModelStateInvalidFilter = true);

builder.Services.AddEndpointsApiExplorer();

// --- Swagger/OpenAPI ---
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Patient API",
        Version = "v1",
        Description = "Endpoints for patient registration and related operations."
    });

    // Include XML comments (enable in .csproj below)
    var xmlName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlName);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

    // (Optional) JWT bearer support — remove if not using auth
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer {your JWT token}"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference
                { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});
// --- end Swagger/OpenAPI ---

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

// 1) Middleman scan for handlers (Application assembly)
builder.Services.AddMiddleman(typeof(RegisterPatientByNoHandler).Assembly);

// 2) Explicit handler registration (guarantees DI can resolve it)
builder.Services.AddTransient<
    IRequestHandler<RegisterPatientByNoCommand, PatientResponse>,
    RegisterPatientByNoHandler>();

// 3) Fallback sender that always works via DI (see class below)
builder.Services.AddScoped<IRequestSender, DiRequestSender>();
builder.Services.AddScoped<
    IRequestHandler<GetAllPatientsQuery, List<PatientResponse>>,
    GetAllPatientsHandler>();
var app = builder.Build();

// Enable Swagger in all environments (limit via config or env if desired)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Patient API v1");
    c.RoutePrefix = "swagger"; // UI at /swagger
    // c.DocumentTitle = "Patient API Docs";
});

app.UseHttpsRedirection();
app.MapControllers();

// Optional: redirect root to Swagger UI
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

/// <summary> Simple sender that resolves IRequestHandler&lt;TReq, TRes&gt; from DI and calls it. </summary>
public interface IRequestSender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default);
}

public sealed class DiRequestSender(IServiceProvider sp) : IRequestSender
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
    {
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        dynamic handler = sp.GetRequiredService(handlerType);
        return handler.Handle((dynamic)request, ct);
    }
}
