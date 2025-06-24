using System;

namespace ApiStarterX.Models
{
    public class TrainingAssignment
    {
        public int Id { get; set; }

        public string ModuleName { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime AssignedDate { get; set; }

        public int DeveloperId { get; set; }
    }
}
