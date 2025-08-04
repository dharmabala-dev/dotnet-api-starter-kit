namespace APIStarterX.Models;

public class Enrollment
{
    public int Id { get; set; }                      
    public string DeveloperId { get; set; } = string.Empty;   
    public int CourseId { get; set; }                
    public DateTime EnrolledOn { get; set; }

    public Course? Course { get; set; }              
}
