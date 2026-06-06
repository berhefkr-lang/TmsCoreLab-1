var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

//app.UseHttpsRedirection();

app.UseRouting();
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
courseCode = "CS-101", studentId = "S-001", letterGrade = "A"
}));
app.UseAuthorization();
app.UseAuthorization();
app.Run();
