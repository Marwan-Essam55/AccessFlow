using AccessFlowAPI.DTOs.AuditEvents;

namespace AccessFlowAPI.Services.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(int requestId, int actorUserId, string eventType);
        Task<AuditEventsPageDto> GetEventsAsync(int? requestId, string? eventType, int page = 1, int pageSize = 20);
    }
}