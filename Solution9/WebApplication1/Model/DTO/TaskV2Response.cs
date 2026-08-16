namespace WebApplication1.Model.DTO
{
    public class TaskV2Response
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // "pending", "in-progress", "completed"
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
