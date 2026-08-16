namespace WebApplication1.Model.DTO
{
    public class TaskV1Response
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
