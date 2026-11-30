using backend.Dtos;
namespace backend.Services;
public interface ICableTicketService
{
    Task<List<TicketResponse>> GetAllAsync(int? siteId = null, int? assigneeUserId = null, int? currentUserId = null, bool dispatcher = false);
    Task<TicketResponse?> GetAsync(int id);
    Task<List<TicketStatusHistoryResponse>> GetHistoryAsync(int ticketId);
    Task<ServiceResult<TicketResponse>> CreateAsync(CreateCableTicketRequest request, int userId);
    Task<ServiceResult<TicketResponse>> AssignAsync(int id, int userId);
    Task<ServiceResult<TicketResponse>> ChangeStatusAsync(int id, string status, int currentUserId, bool dispatcher = false);
    Task<List<SiteResponse>> GetSitesAsync();
}
