using System.ComponentModel.DataAnnotations;

namespace APIStarterX.Models
{
    public class DeveloperModel
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        [EmailAddress]
        [Required]
        public string? Email { get; set; }
        [Required]
        public string Password { get; set; }
        public string Role { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public List<TrainingModel> Training { get; set; } = new List<TrainingModel>();

    }
}
