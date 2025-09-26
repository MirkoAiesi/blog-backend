namespace YourNamespace.Models
{
    public class Messages
    {
        public int Id { get; set; } // clé primaire
        public required string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}