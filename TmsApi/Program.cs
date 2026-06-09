
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// ==========================
// VALIDATE DI SCOPES
// ==========================

builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

// ==========================
// SERVICES
// ==========================

builder.Services.AddControllers();

// Enrollment services
builder.Services.AddSingleton<EnrollmentWorker>();

builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

// ==========================
// OPTIONS PATTERN
// ==========================

builder.Services
    .AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();

var app = builder.Build();

// ==========================
// MIDDLEWARE PIPELINE
// ==========================

//app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// ==========================
// TEST ENDPOINTS
// ==========================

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

app.Run();


// ==========================
// PAYMENT OPTIONS
// ==========================

public class PaymentOptions
{
    [Required]
    public required string GatewayUrl { get; init; }

    [Range(100, 100000)]
    public decimal MaxDepositBirr { get; init; }
}
