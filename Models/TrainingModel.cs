using System.ComponentModel.DataAnnotations;

namespace APIStarterX.Models
{
    public class TrainingModel
    {
        public int Id { get; set; }
        [Required]
        public string ModuleName { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime AssignedDate { get; set; }
        public int DeveloperId { get; set; }
    }
}
