using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketApi.Data;
using TicketApi.DTOs;
using TicketApi.Models;

namespace TicketApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TicketMessagesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public TicketMessagesController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<ActionResult<TicketMessageReadDto>> Create(TicketMessageCreateDto dto)
    {
        //Check Ticket
        var ticketExists = await _context.Tickets.AnyAsync(t => t.Id == dto.TicketId);

        if (!ticketExists)
        {
            return NotFound(new
            {
                message = $"Ticket mit ID {dto.TicketId} wurde nicht gefunden."
            });
        }

        //Create Message
        var ticketMessage = new TicketMessage
        {
            TicketId = dto.TicketId,
            Author = dto.Author,
            Text = dto.Text,
        };

        _context.TicketMessages.Add(ticketMessage);
        await _context.SaveChangesAsync();

        var result = ToReadDto(ticketMessage);

        return CreatedAtAction(
            nameof(GetById),
            new { id = ticketMessage.Id },
            result
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TicketMessageReadDto>> GetById(int id)
    {
        var ticketMessage = await _context.TicketMessages.FindAsync(id);

        if (ticketMessage == null)
        {
            return NotFound(new
            {
                message = $"TicketMessage mit ID {id} wurde nicht gefunden."
            });
        }

        return Ok(ToReadDto(ticketMessage));
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<TicketMessageReadDto>> Patch(int id, TicketMessageUpdateDto dto)
    {
        //Get TicketMessage
        var ticketMessage = await _context.TicketMessages.FindAsync(id);
        //Check TicketMessage
        if (ticketMessage == null)
        {
            return NotFound(new
            {
                message = $"TicketMessage mit ID {id} wurde nicht gefunden."
            });
        }

        //Patch TicketMessage
        _mapper.Map(dto, ticketMessage);
        await _context.SaveChangesAsync();


        //Return TicketMessage
        return Ok(ToReadDto(ticketMessage));

    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ticketMessage = await _context.TicketMessages.FindAsync(id);

        if (ticketMessage == null)
        {
            return NotFound();
        }

        _context.TicketMessages.Remove(ticketMessage);
        await _context.SaveChangesAsync();

        return NoContent();
    }


    private static TicketMessageReadDto ToReadDto(TicketMessage ticketMessage)
    {
        return new TicketMessageReadDto
        {
            Id = ticketMessage.Id,
            TicketId = ticketMessage.TicketId,
            Author = ticketMessage.Author,
            Text = ticketMessage.Text,
            CreatedAt = ticketMessage.CreatedAt
        };
    }
}