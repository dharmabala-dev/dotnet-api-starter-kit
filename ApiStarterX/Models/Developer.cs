using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ApiStarterX.Models
{
    public class Developer
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Role { get; set; }

        public DateTime DateOfJoining { get; set; }

        public string? Password { get; set; } 

        public List<TrainingAssignment> Trainings { get; set; } = new();
    }
}
