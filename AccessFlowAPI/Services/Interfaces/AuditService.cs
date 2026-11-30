using AccessFlow;
using AccessFlowAPI.DTOs.AuditEvents;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AccessFlowAPI.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbcontext _context;

        public AuditService(AppDbcontext context)
        {
            _context = context;
        }

        public async Task LogAsync(int requestId, int actorUserId, string eventType)
        {
            var auditEvent = new AuditEvent
            {
                RequestId = requestId,
                ActorUserId = actorUserId,
                EventType = eventType,
                OccurredAtUtc = DateTime.UtcNow
            };

            _context.AuditEvents.Add(auditEvent);
            await _context.SaveChangesAsync();
        }

        public async Task<AuditEventsPageDto> GetEventsAsync(
            int? requestId, string? eventType, int page = 1, int pageSize = 20)
        {
            // حماية السيرفر من قيم غير منطقية في الـ Pagination
            page = page < 1 ? 1 : page;
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = _context.AuditEvents
                .AsNoTracking()
                .AsQueryable();

            if (requestId.HasValue)
                query = query.Where(e => e.RequestId == requestId.Value);

            if (!string.IsNullOrWhiteSpace(eventType))
                query = query.Where(e => e.EventType == eventType.Trim());

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(e => e.OccurredAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new AuditEventResponseDto
                {
                    AuditEventId = e.AuditEventId,
                    RequestId = e.RequestId,
                    EventType = e.EventType,
                    OccurredAtUtc = e.OccurredAtUtc,
                    ActorUserId = e.ActorUserId,
                    ActorName = e.Actor.DisplayName,
                    RequesterName = e.Request.RequestedBy.DisplayName,
                    ResourceName = e.Request.Permission.Resource.Name,
                    Operation = e.Request.Permission.Operation
                })
                .ToListAsync();

            return new AuditEventsPageDto
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = items
            };
        }
    }
}