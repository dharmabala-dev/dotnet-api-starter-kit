namespace ApiStarterX.Models
{
    public class Registration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string UserId { get; set; }
        public DateTime RegisteredAt { get; set; }

        // Navigation property
        public EventModel Event { get; set; }
    }
}
