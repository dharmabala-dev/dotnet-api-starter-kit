namespace ApiStarterX.Models
{
    public class EventModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public int CreatedByUserId { get; set; }
        public UserModel CreatedByUser { get; set; }
    }
}
