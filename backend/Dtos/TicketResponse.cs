namespace backend.Dtos;
public sealed record TicketResponse(int Id, string Number, string Title, string Description, string Status, int SiteId, string SiteName, int CreatedByUserId, int? AssigneeUserId, string? AssigneeLogin, DateTime CreatedAt)
{
    public static TicketResponse From(Models.CableTicket t, string siteName, string? assigneeLogin) => new(t.Id,t.Number,t.Title,t.Description,t.Status,t.SiteId,siteName,t.CreatedByUserId,t.AssigneeUserId,assigneeLogin,t.CreatedAt);
}
public sealed record SiteResponse(int Id, string Name);
public sealed record TicketStatusHistoryResponse(int Id, int TicketId, string? FromStatus, string ToStatus, int ChangedByUserId, DateTime ChangedAt);
public sealed record LoginRequest(string Login, string Password);
