using Microsoft.AspNetCore.Mvc;
using SupportTickets.Models;

namespace SupportTickets.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private static readonly List<Ticket> Tickets = new()
    {
        new Ticket { Id = 1, Title = "Не работает принтер", Priority = "High", Status = "New", CreatedAt = DateTime.UtcNow },
        new Ticket { Id = 2, Title = "Вопрос по 1С", Priority = "Medium", Status = "InProgress", CreatedAt = DateTime.UtcNow },
        new Ticket { Id = 3, Title = "Закончилась бумага", Priority = "Low", Status = "Done", CreatedAt = DateTime.UtcNow }
    };

    private static int _nextId = 4;

    [HttpGet]
    public ActionResult<IEnumerable<Ticket>> GetAll([FromQuery] string? status, [FromQuery] string? priority)
    {
        var query = Tickets.AsEnumerable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(priority))
        {
            query = query.Where(t => t.Priority.Equals(priority, StringComparison.OrdinalIgnoreCase));
        }

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Ticket> GetById(int id)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound();
        }
        return Ok(ticket);
    }

    [HttpPost]
    public ActionResult<Ticket> Create([FromBody] CreateTicketRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Title) || request.Title.Length < 3 || request.Title.Length > 100)
        {
            return BadRequest();
        }

        var validPriorities = new[] { "Low", "Medium", "High" };
        if (!validPriorities.Contains(request.Priority))
        {
            return BadRequest();
        }

        var ticket = new Ticket
        {
            Id = _nextId++,
            Title = request.Title,
            Priority = request.Priority,
            Status = "New",
            CreatedAt = DateTime.UtcNow
        };

        Tickets.Add(ticket);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    [HttpPost("{id}/close")]
    public IActionResult Close(int id)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound();
        }

        if (ticket.Status == "Done")
        {
            return Conflict();
        }

        ticket.Status = "Done";
        return Ok(ticket);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var ticket = Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return NotFound();
        }

        Tickets.Remove(ticket);
        return NoContent();
    }

    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        var stats = new
        {
            total = Tickets.Count,
            newCount = Tickets.Count(t => t.Status == "New"),
            inProgressCount = Tickets.Count(t => t.Status == "InProgress"),
            doneCount = Tickets.Count(t => t.Status == "Done"),
            highPriorityCount = Tickets.Count(t => t.Priority == "High")
        };

        return Ok(stats);
    }
}