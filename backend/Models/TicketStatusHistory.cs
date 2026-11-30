namespace backend.Models;

public sealed class TicketStatusHistory
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public CableTicket Ticket { get; set; } = null!;
    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = "New";
    public int ChangedByUserId { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
