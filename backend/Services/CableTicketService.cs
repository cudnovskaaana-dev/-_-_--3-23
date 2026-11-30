using backend.Dtos;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
namespace backend.Services;
public sealed class CableTicketService(AppDbContext db) : ICableTicketService
{
    private IQueryable<TicketResponse> Projection(IQueryable<CableTicket> tickets) => tickets.Select(t => new TicketResponse(t.Id, t.Number, t.Title, t.Description, t.Status, t.SiteId, db.NetworkSites.Where(s => s.Id == t.SiteId).Select(s => s.Name).FirstOrDefault() ?? "", t.CreatedByUserId, t.AssigneeUserId, db.AppUsers.Where(u => u.Id == t.AssigneeUserId).Select(u => u.Login).FirstOrDefault(), t.CreatedAt));

    public async Task<List<TicketResponse>> GetAllAsync(int? siteId = null, int? assigneeUserId = null, int? currentUserId = null, bool dispatcher = false)
    {
        var tickets = db.CableTickets.AsNoTracking();
        if (siteId.HasValue) tickets = tickets.Where(x => x.SiteId == siteId.Value);
        if (dispatcher && assigneeUserId.HasValue) tickets = tickets.Where(x => x.AssigneeUserId == assigneeUserId.Value);
        if (!dispatcher) tickets = tickets.Where(x => x.AssigneeUserId == currentUserId);
        return await Projection(tickets.OrderByDescending(x => x.Id)).ToListAsync();
    }

    public Task<TicketResponse?> GetAsync(int id) => Projection(db.CableTickets.AsNoTracking().Where(x => x.Id == id)).FirstOrDefaultAsync();
    public async Task<List<TicketStatusHistoryResponse>> GetHistoryAsync(int ticketId) => await db.TicketStatusHistory.AsNoTracking().Where(x => x.TicketId == ticketId).OrderBy(x => x.Id).Select(x => new TicketStatusHistoryResponse(x.Id, x.TicketId, x.FromStatus, x.ToStatus, x.ChangedByUserId, x.ChangedAt)).ToListAsync();
    public async Task<List<SiteResponse>> GetSitesAsync() => await db.NetworkSites.AsNoTracking().OrderBy(x => x.Name).Select(x => new SiteResponse(x.Id, x.Name)).ToListAsync();

    public async Task<ServiceResult<TicketResponse>> CreateAsync(CreateCableTicketRequest request, int userId)
    {
        if (!await db.NetworkSites.AnyAsync(x => x.Id == request.SiteId)) return ServiceResult<TicketResponse>.Failure(ServiceError.NotFound, "Участок не найден.");
        var item = new CableTicket { Title = request.Title.Trim(), SiteId = request.SiteId, Description = request.Description.Trim(), CreatedByUserId = userId };
        item.StatusHistory.Add(new TicketStatusHistory { FromStatus = null, ToStatus = item.Status, ChangedByUserId = userId });
        db.CableTickets.Add(item);
        await db.SaveChangesAsync();
        return ServiceResult<TicketResponse>.Success((await GetAsync(item.Id))!);
    }

    public async Task<ServiceResult<TicketResponse>> AssignAsync(int id, int userId)
    {
        var item = await db.CableTickets.FindAsync(id);
        if (item is null) return ServiceResult<TicketResponse>.Failure(ServiceError.NotFound, "Заявка не найдена.");
        if (item.Status != "New") return ServiceResult<TicketResponse>.Failure(ServiceError.Conflict, "Назначать можно только новую заявку.");
        if (!await db.AppUsers.AnyAsync(x => x.Id == userId && x.Role == "Electrician")) return ServiceResult<TicketResponse>.Failure(ServiceError.NotFound, "Электромонтёр не найден.");
        item.AssigneeUserId = userId;
        await db.SaveChangesAsync();
        return ServiceResult<TicketResponse>.Success((await GetAsync(id))!);
    }

    public async Task<ServiceResult<TicketResponse>> ChangeStatusAsync(int id, string status, int currentUserId, bool dispatcher = false)
    {
        var item = await db.CableTickets.FindAsync(id);
        if (item is null) return ServiceResult<TicketResponse>.Failure(ServiceError.NotFound, "Заявка не найдена.");
        if (status is not ("New" or "InProgress" or "Closed" or "Cancelled")) return ServiceResult<TicketResponse>.Failure(ServiceError.InvalidInput, "Недопустимый статус.");
        if (dispatcher)
        {
            if (status != "Cancelled") return ServiceResult<TicketResponse>.Failure(ServiceError.Forbidden, "Диспетчер может только отменить новую заявку.");
        }
        else if (item.AssigneeUserId != currentUserId)
        {
            return ServiceResult<TicketResponse>.Failure(ServiceError.Forbidden, "Нет доступа к этой заявке.");
        }

        var allowed = dispatcher
            ? item.Status == "New" && status == "Cancelled"
            : (item.Status, status) is ("New", "InProgress") or ("InProgress", "Closed") or ("New", "Cancelled");
        if (!allowed) return ServiceResult<TicketResponse>.Failure(ServiceError.Conflict, "Недопустимый переход статуса.");
        if (status == "InProgress" && item.AssigneeUserId is null) return ServiceResult<TicketResponse>.Failure(ServiceError.Conflict, "Нельзя начать работу без назначенного электромонтёра.");
        var previousStatus = item.Status;
        item.Status = status;
        item.StatusHistory.Add(new TicketStatusHistory { FromStatus = previousStatus, ToStatus = status, ChangedByUserId = currentUserId });
        await db.SaveChangesAsync();
        return ServiceResult<TicketResponse>.Success((await GetAsync(id))!);
    }
}
