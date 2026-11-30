using backend.Dtos;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
namespace backend.Services;
public sealed class CableTicketService(AppDbContext db) : ICableTicketService
{
    private IQueryable<TicketResponse> Projection() => db.CableTickets.AsNoTracking().Select(t => new TicketResponse(t.Id, t.Number, t.Title, t.Description, t.Status, t.SiteId, db.NetworkSites.Where(s => s.Id == t.SiteId).Select(s => s.Name).FirstOrDefault() ?? "", t.CreatedByUserId, t.AssigneeUserId, db.AppUsers.Where(u => u.Id == t.AssigneeUserId).Select(u => u.Login).FirstOrDefault(), t.CreatedAt));

    public async Task<List<TicketResponse>> GetAllAsync(int? siteId = null, int? assigneeUserId = null, int? currentUserId = null, bool dispatcher = false)
    {
        var query = Projection();
        if (siteId.HasValue) query = query.Where(x => x.SiteId == siteId.Value);
        if (dispatcher && assigneeUserId.HasValue) query = query.Where(x => x.AssigneeUserId == assigneeUserId.Value);
        if (!dispatcher) query = query.Where(x => x.AssigneeUserId == currentUserId);
        return await query.OrderByDescending(x => x.Id).ToListAsync();
    }

    public Task<TicketResponse?> GetAsync(int id) => Projection().FirstOrDefaultAsync(x => x.Id == id);
    public async Task<List<SiteResponse>> GetSitesAsync() => await db.NetworkSites.AsNoTracking().OrderBy(x => x.Name).Select(x => new SiteResponse(x.Id, x.Name)).ToListAsync();

    public async Task<ServiceResult<TicketResponse>> CreateAsync(CreateCableTicketRequest request, int userId)
    {
        if (!await db.NetworkSites.AnyAsync(x => x.Id == request.SiteId)) return ServiceResult<TicketResponse>.Failure(ServiceError.NotFound, "Участок не найден.");
        var item = new CableTicket { Title = request.Title.Trim(), SiteId = request.SiteId, Description = request.Description.Trim(), CreatedByUserId = userId };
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

    public async Task<ServiceResult<TicketResponse>> ChangeStatusAsync(int id, string status, int? currentUserId = null, bool dispatcher = false)
    {
        var item = await db.CableTickets.FindAsync(id);
        if (item is null) return ServiceResult<TicketResponse>.Failure(ServiceError.NotFound, "Заявка не найдена.");
        if (status is not ("New" or "InProgress" or "Closed" or "Cancelled")) return ServiceResult<TicketResponse>.Failure(ServiceError.InvalidInput, "Недопустимый статус.");
        if (!dispatcher && item.AssigneeUserId != currentUserId) return ServiceResult<TicketResponse>.Failure(ServiceError.Forbidden, "Нет доступа к этой заявке.");
        var allowed = (item.Status, status) is ("New", "InProgress") or ("InProgress", "Closed") or ("New", "Cancelled");
        if (!allowed) return ServiceResult<TicketResponse>.Failure(ServiceError.Conflict, "Недопустимый переход статуса.");
        if (status == "InProgress" && item.AssigneeUserId is null) return ServiceResult<TicketResponse>.Failure(ServiceError.Conflict, "Нельзя начать работу без назначенного электромонтёра.");
        item.Status = status;
        await db.SaveChangesAsync();
        return ServiceResult<TicketResponse>.Success((await GetAsync(id))!);
    }
}
