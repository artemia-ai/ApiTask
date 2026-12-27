namespace SupportTickets.Models;

public class CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
}