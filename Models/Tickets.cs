namespace TicketApi.Models;

public enum TicketStatus
{
    Open,
    InProgress,
    Done
}

public enum TicketPriority
{
    Low,
    Medium,
    High,
    Critical
}

public class Ticket
{
    public int Id { get; set; }

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";

    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<TicketMessage> Messages { get; set; } = new();
}

public class TicketMessage
{
    public int Id { get; set; }

    // Foreign Key
    public int TicketId { get; set; }

    // Navigation Property (optional aber sehr sinnvoll)
    public Ticket Ticket { get; set; } = null!;

    public string Author { get; set; } = "";
    public string Text { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}