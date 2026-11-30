using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace backend.Controllers;

[ApiController, Authorize, Route("api/cable-tickets")]
public sealed class CableTicketsController(ICableTicketService service) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool Dispatcher => User.IsInRole("Dispatcher");

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? siteId, [FromQuery] int? assigneeUserId) => Ok(await service.GetAllAsync(siteId, assigneeUserId, UserId, Dispatcher));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var ticket = await service.GetAsync(id);
        if (ticket is null) return Problem(statusCode: 404, title: "Заявка не найдена.");
        if (!Dispatcher && ticket.AssigneeUserId != UserId) return Forbid();
        return Ok(ticket);
    }

    [HttpGet("{id:int}/history")]
    public async Task<IActionResult> GetHistory(int id)
    {
        var ticket = await service.GetAsync(id);
        if (ticket is null) return Problem(statusCode: 404, title: "Заявка не найдена.");
        if (!Dispatcher && ticket.AssigneeUserId != UserId) return Forbid();
        return Ok(await service.GetHistoryAsync(id));
    }

    [HttpGet("/api/network-sites")]
    public async Task<IActionResult> Sites() => Ok(await service.GetSitesAsync());

    [HttpPost, Authorize(Roles = "Dispatcher")]
    public async Task<IActionResult> Create(CreateCableTicketRequest request)
    {
        var result = await service.CreateAsync(request, UserId);
        if (result.Error != ServiceError.None) return Failure(result);
        return CreatedAtAction(nameof(Get), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPatch("{id:int}/assignee"), Authorize(Roles = "Dispatcher")]
    public async Task<IActionResult> Assign(int id, AssignCableTicketRequest request)
    {
        var result = await service.AssignAsync(id, request.AssigneeUserId);
        return result.Error == ServiceError.None ? Ok(result.Value) : Failure(result);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, ChangeCableTicketStatusRequest request)
    {
        var result = await service.ChangeStatusAsync(id, request.Status, UserId, Dispatcher);
        return result.Error == ServiceError.None ? Ok(result.Value) : Failure(result);
    }

    private ObjectResult Failure<T>(ServiceResult<T> result)
    {
        var status = result.Error switch
        {
            ServiceError.InvalidInput => 400,
            ServiceError.NotFound => 404,
            ServiceError.Conflict => 409,
            ServiceError.Forbidden => 403,
            _ => 500
        };
        return Problem(statusCode: status, title: result.Message);
    }
}
