using System.ComponentModel.DataAnnotations;

namespace TicketApi.DTOs;

public class TicketMessageCreateDto
{
    [Required]
    public int TicketId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = "";

    [Required]
    [MaxLength(1000)]
    public string Text { get; set; } = "";
}

public class TicketMessageUpdateDto
{
    [MaxLength(1000)]
    public string Text { get; set; } = "";
}

public class TicketMessageReadDto
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string Author { get; set; } = "";
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}