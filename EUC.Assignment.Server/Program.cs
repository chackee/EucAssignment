using EUC.Assignment.Server.Extensions;
using EUC.Assignment.Server.Mapper;
using EUC.Assignment.Server.Storage;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicyName = "AllowWebClient";

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        policy.WithOrigins(
                "http://localhost:5010",
                "https://localhost:7085"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


builder.Services.AddControllers();
builder.Services.AddOpenApi();

Console.WriteLine($"### ENVIRONMENT: {builder.Environment.EnvironmentName} ###");

if (builder.Environment.IsEnvironment("Test"))
{
    builder.Services.AddDbContext<EucDbContext
        >(options =>
        options.UseInMemoryDatabase("EucAssignmentTests"));
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("EucDatabase");
    builder.Services.AddDatabase(connectionString);
}


builder.Services.AddSerilog();
builder.Services.RegisterServices();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile(new ContactFormProfile());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("cs-CZ")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors(CorsPolicyName);
app.UseExceptionHandler("/error");


app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Map("/error", (HttpContext httpContext, ILogger<Program> logger, IHostEnvironment env) =>
{
    var exceptionFeature = httpContext.Features.Get<IExceptionHandlerFeature>();
    var exception = exceptionFeature?.Error;

    if (exception != null)
    {
        logger.LogError(exception, "Unhandled exception caught by global handler.");
    }

    var statusCode = (int)HttpStatusCode.InternalServerError;
    httpContext.Response.StatusCode = statusCode;

    var problemDetails = new ProblemDetails
    {
        Type = "https://httpstatuses.com/500",
        Title = "An unexpected error occurred.",
        Status = statusCode,
        Detail = env.IsDevelopment()
            ? exception?.Message
            : "Please contact support if the problem persists.",
        Instance = httpContext.Request.Path
    };

    return Results.Json(problemDetails);
});

app.Run();
