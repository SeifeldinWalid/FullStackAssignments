namespace WebApplication1.Model
{
    public class Tasks
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public DateTime? CreatedAt { get; set; }

        //Foreign key to the User entity
        public int UserId { get; set; }

        //Mavigation property to join between two tables
        public Users? User { get; set; }
    }
}
