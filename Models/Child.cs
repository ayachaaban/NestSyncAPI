namespace NestSyncAPI.Models;

public class Child
{
    public int Id { get; set; }
    public int ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Dob { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public int Age { get; set; }
    public int AgeMonths { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string Teacher { get; set; } = "Not yet assigned";
    public string? Avatar { get; set; }
    public string Allergies { get; set; } = "None";
    public string BloodType { get; set; } = string.Empty;
}
