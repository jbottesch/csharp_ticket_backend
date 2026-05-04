using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketApi.Data;
using TicketApi.DTOs;
using TicketApi.Models;

namespace TicketApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public TicketsController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<TicketReadDto>> Create(TicketCreateDto dto)
    {
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var result = ToReadDto(ticket);

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticket.Id },
            result
        );
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketReadDto>>> GetList([FromQuery] TicketQueryDto query)
    {
        var ticket = await _context.Tickets.AsQueryable().ApplyFilters(query).ToListAsync();

        return Ok(ticket.Select(t => ToReadDto(t)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketReadDto>> GetById(int id)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return NotFound(new
            {
                message = $"Ticket mit ID {id} wurde nicht gefunden."
            });
        }

        return Ok(ToReadDto(ticket));
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<TicketReadDto>> Patch(int id, TicketUpdateDto dto)
    {
        //Get Ticket
        var ticket = await _context.Tickets
            .Include(t => t.Messages)
            .FirstOrDefaultAsync(t => t.Id == id);

        //Check Ticket
        if (ticket == null)
        {
            return NotFound(new
            {
                message = $"Ticket mit ID {id} wurde nicht gefunden."
            });
        }

        //Patch Ticket
        _mapper.Map(dto, ticket);
        await _context.SaveChangesAsync();


        //Return Ticket
        return Ok(ToReadDto(ticket));

    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();

        return NoContent();
    }


    private static TicketReadDto ToReadDto(Ticket ticket)
    {
        return new TicketReadDto
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedAt = ticket.CreatedAt,

            Messages = ticket.Messages
                .Select(m => new TicketMessageReadDto
                {
                    Id = m.Id,
                    TicketId = m.TicketId,
                    Author = m.Author,
                    Text = m.Text,
                    CreatedAt = m.CreatedAt
                })
                .ToList()
        };
    }
}