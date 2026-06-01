using System.Data;

String?region =null;
String? UpperRegion = region?.ToUpper();
    Console.WriteLine($"Region(conditional) : {UpperRegion}");



//
region??="Addis Ababa";
Console.WriteLine($"region(assigned):{region}");
    
//

String studentName ="Abeba";
String studentId = "STU - 001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;//
DateTime enrolledAt =DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student:{studentName}({studentId})");
Console.WriteLine($"Grant:{grantAmount:F2}");
Console.WriteLine($"Courses:{enrollmentCount}");
Console.WriteLine($"Enrolled:{enrolledAt:YYYY-MM-dd}");
Console.WriteLine($"campus:{campusRegion??" Not assigned"}");

// M1, lab1,exercise 2double grantPerStudent = 1999.99;
// double totalAllocation = grantPerStudent * 100_000;
// Console.WriteLine($"Total allocated (double): {totalAllocation}");                                  

// Fixed implementation — exact financial math
decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocation}"); 
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

// ex 3
// Legacy implementation — what the logging service did to the data
public class Enrollment {
public string StudentId { get; set; } = string.Empty; public string CourseCode { get; set; } = string.Empty; public DateTime ProcessedAt { get; set; }
}
// Somewhere in the logging pipeline:
// enrollment.CourseCode = null; // ← No compiler error. Data silently corrupted.

    

    
    
    
    
    
    

        
    
