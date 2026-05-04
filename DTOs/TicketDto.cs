using System.ComponentModel.DataAnnotations;
using TicketApi.Models;

namespace TicketApi.DTOs;

public class TicketCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = "";

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = "";

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
}

public class TicketUpdateDto
{
    [MaxLength(100)]
    public string? Title { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }
}

public class TicketReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<TicketMessageReadDto> Messages { get; set; } = new();

}

public class TicketQueryDto
{
    /// <summary>
    /// Filter by multiple statuses (comma-separated), e.g. Open,InProgress
    /// </summary>
    public List<TicketStatus>? Status { get; set; }

    /// <summary>
    /// Filter by multiple priorities (comma-separated)
    /// </summary>
    public List<TicketPriority>? Priority { get; set; }

    public string? Sort { get; set; }
}