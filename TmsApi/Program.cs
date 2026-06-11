using System.ComponentModel.DataAnnotations;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


// VALIDATE DI SCOPES

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});


// SERVICES

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddProblemDetails();

// Enrollment services
builder.Services.AddSingleton<EnrollmentWorker>();

builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();


// OPTIONS PATTERN

builder.Services
    .AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();


// MIDDLEWARE PIPELINE


app.UseExceptionHandler();

app.UseStatusCodePages();

//app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();


// DEVELOPMENT ONLY

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
app.UseSwaggerUI();

    app.MapScalarApiReference();
}


// CONTROLLERS

app.MapControllers();


// TEST ENDPOINTS


app.MapGet("/api/assessments/results", () =>
    Results.Ok(new
    {
        courseCode = "CS-101",
        studentId = "S-001",
        letterGrade = "A"
    }));

app.MapGet("/api/enrollments/worker-smoke",
    (EnrollmentWorker worker) =>
{
    worker.ProcessBatch();

    return Results.Ok("processed");
});


// PROBLEMDETAILS TEST

app.MapGet("/api/error", () =>
{
    throw new TmsDatabaseException(
        "Simulated database failure for ProblemDetails testing");
});

app.Run();


// PAYMENT OPTIONS

public class PaymentOptions
{
    [Required]
    public required string GatewayUrl { get; init; }

    [Range(100, 100000)]
    public decimal MaxDepositBirr { get; init; }
}


// CUSTOM EXCEPTION

public class TmsDatabaseException(string message)
    : Exception(message);