using AccessFlow;
using AccessFlowAPI.Common;
using AccessFlowAPI.DTOs.AccessRequests;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AccessFlowAPI.Services
{
    public class AccessRequestService : IAccessRequestService
    {
        private readonly AppDbcontext _context;
        private readonly IAuditService _auditService;
        private readonly INotificationService _notificationService;

        public AccessRequestService(AppDbcontext context, IAuditService auditService, INotificationService notificationService)
        {
            _context = context;
            _auditService = auditService;
            _notificationService = notificationService;
        }

        public async Task<ServiceResult<AccessRequestResponseDto>> CreateAsync(int requesterId, CreateAccessRequestDto dto)
        {
            var permissionExists = await _context.Permissions
                .AnyAsync(p => p.PermissionId == dto.PermissionId);

            if (!permissionExists)
                return ServiceResult<AccessRequestResponseDto>.Fail("Permission not found.", 404);

            var now = DateTime.UtcNow;
            var hasActiveOrOpenRequest = await _context.AccessRequests.AnyAsync(r =>
                r.RequestedByUserId == requesterId &&
                r.PermissionId == dto.PermissionId &&
                (
                    r.Status == AccessRequestStatus.Pending ||
                    (r.Status == AccessRequestStatus.Approved && (r.Grant == null || r.Grant.ExpiresAtUtc > now))
                ));

            if (hasActiveOrOpenRequest)
                return ServiceResult<AccessRequestResponseDto>.Fail(
                    "You already have an open request or an active grant for this permission.", 409);

            var request = new AccessRequest
            {
                RequestedByUserId = requesterId,
                PermissionId = dto.PermissionId,
                RequestedDurationDays = dto.RequestedDurationDays,
                Reason = dto.Reason.Trim(),
                RequestedAtUtc = now,
                Status = AccessRequestStatus.Pending
            };

            _context.AccessRequests.Add(request);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(request.RequestId, requesterId, AuditEventTypes.RequestCreated);

            var managerId = await _context.Users
                .Where(u => u.Id == requesterId)
                .Select(u => u.ManagerId)
                .FirstOrDefaultAsync();

            if (managerId.HasValue)
            {
                await _notificationService.NotifyUserAsync(
                    managerId.Value,
                    AuditEventTypes.RequestCreated,
                    $"New access request #{request.RequestId} is waiting for your approval.",
                    new { request.RequestId });
            }

            var resultDto = await ProjectToDto(_context.AccessRequests
                .AsNoTracking()
                .Where(r => r.RequestId == request.RequestId))
                .FirstAsync();

            return ServiceResult<AccessRequestResponseDto>.Ok(resultDto, 201);
        }

        public async Task<List<AccessRequestResponseDto>> GetMyRequestsAsync(int requesterId)
        {
            return await ProjectToDto(_context.AccessRequests
                .AsNoTracking()
                .Where(r => r.RequestedByUserId == requesterId)
                .OrderByDescending(r => r.RequestedAtUtc))
                .ToListAsync();
        }

        public async Task<List<AccessRequestResponseDto>> GetPendingForManagerAsync(int managerId)
        {
            return await ProjectToDto(_context.AccessRequests
                .AsNoTracking()
                .Where(r => r.Status == AccessRequestStatus.Pending && r.RequestedBy.ManagerId == managerId)
                .OrderBy(r => r.RequestedAtUtc))
                .ToListAsync();
        }

        public async Task<ServiceResult<AccessRequestResponseDto>> ManagerDecisionAsync(
            int requestId, int managerId, RequestDecisionDto dto)
        {
            var request = await _context.AccessRequests
                .Include(r => r.RequestedBy)
                .FirstOrDefaultAsync(r => r.RequestId == requestId);

            if (request == null)
                return ServiceResult<AccessRequestResponseDto>.Fail("Access request not found.", 404);

            if (request.RequestedBy.ManagerId != managerId)
                return ServiceResult<AccessRequestResponseDto>.Fail(
                    "You are not authorized to decide on this employee's request.", 403);

            if (request.Status != AccessRequestStatus.Pending)
                return ServiceResult<AccessRequestResponseDto>.Fail(
                    "This request has already been decided.", 400);

            request.Status = dto.Approve ? AccessRequestStatus.Approved : AccessRequestStatus.Rejected;
            request.DecidedByUserId = managerId;
            request.DecidedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var eventType = dto.Approve ? AuditEventTypes.ManagerApproved : AuditEventTypes.ManagerRejected;
            await _auditService.LogAsync(request.RequestId, managerId, eventType);

            if (dto.Approve)
            {
                await _notificationService.NotifyUserAsync(
                    request.RequestedByUserId,
                    AuditEventTypes.ManagerApproved,
                    $"Your request #{request.RequestId} was approved by your manager and sent to IT.",
                    new { request.RequestId });

                await _notificationService.NotifyItGroupAsync(
                    AuditEventTypes.ManagerApproved,
                    $"Access request #{request.RequestId} is approved and ready for IT provisioning.",
                    new { request.RequestId });
            }
            else
            {
                await _notificationService.NotifyUserAsync(
                    request.RequestedByUserId,
                    AuditEventTypes.ManagerRejected,
                    $"Your request #{request.RequestId} was rejected by your manager.",
                    new { request.RequestId });
            }

            var resultDto = await ProjectToDto(_context.AccessRequests
                .AsNoTracking()
                .Where(r => r.RequestId == request.RequestId))
                .FirstAsync();

            return ServiceResult<AccessRequestResponseDto>.Ok(resultDto);
        }

        public async Task<List<AccessRequestResponseDto>> GetPendingForItAsync()
        {
            return await ProjectToDto(_context.AccessRequests
                .AsNoTracking()
                .Where(r => r.Status == AccessRequestStatus.Approved && r.Grant == null)
                .OrderBy(r => r.DecidedAtUtc))
                .ToListAsync();
        }

        public async Task<ServiceResult<AccessRequestResponseDto>> ItDecisionAsync(
            int requestId, int itUserId, RequestDecisionDto dto)
        {
            var request = await _context.AccessRequests
                .Include(r => r.Grant)
                .FirstOrDefaultAsync(r => r.RequestId == requestId);

            if (request == null)
                return ServiceResult<AccessRequestResponseDto>.Fail("Access request not found.", 404);

            if (request.Grant != null)
                return ServiceResult<AccessRequestResponseDto>.Fail(
                    "Access grant has already been activated for this request.", 400);

            if (request.Status != AccessRequestStatus.Approved)
                return ServiceResult<AccessRequestResponseDto>.Fail(
                    "Only manager-approved requests can be provisioned by IT.", 400);

            var now = DateTime.UtcNow;

            if (dto.Approve)
            {
                var grant = new AccessGrant
                {
                    RequestId = request.RequestId,
                    ActivatedByUserId = itUserId,
                    StartsAtUtc = now,
                    ExpiresAtUtc = now.AddDays(request.RequestedDurationDays)
                };

                _context.AccessGrants.Add(grant);
            }
            else
            {
                request.Status = AccessRequestStatus.Rejected;
                request.DecidedByUserId = itUserId;
                request.DecidedAtUtc = now;
            }

            await _context.SaveChangesAsync();

            var eventType = dto.Approve ? AuditEventTypes.ItProvisioned : AuditEventTypes.ItRejected;
            await _auditService.LogAsync(request.RequestId, itUserId, eventType);

            var msg = dto.Approve
                ? $"Your access request #{request.RequestId} has been provisioned and is now active."
                : $"Your access request #{request.RequestId} was rejected by IT.";

            await _notificationService.NotifyUserAsync(
                request.RequestedByUserId,
                eventType,
                msg,
                new { request.RequestId });

            var resultDto = await ProjectToDto(_context.AccessRequests
                .AsNoTracking()
                .Where(r => r.RequestId == request.RequestId))
                .FirstAsync();

            return ServiceResult<AccessRequestResponseDto>.Ok(resultDto);
        }

        private static IQueryable<AccessRequestResponseDto> ProjectToDto(IQueryable<AccessRequest> query)
        {
            return query.Select(r => new AccessRequestResponseDto
            {
                RequestId = r.RequestId,
                Status = r.Status.ToString(),
                Reason = r.Reason,
                RequestedDurationDays = r.RequestedDurationDays,
                RequestedAtUtc = r.RequestedAtUtc,
                RequesterId = r.RequestedByUserId,
                RequesterName = r.RequestedBy.DisplayName,
                PermissionId = r.PermissionId,
                ResourceName = r.Permission.Resource.Name,
                Operation = r.Permission.Operation,
                DecidedByName = r.DecidedBy != null ? r.DecidedBy.DisplayName : null,
                DecidedAtUtc = r.DecidedAtUtc,
                IsActivated = r.Grant != null,
                GrantId = r.Grant != null ? (int?)r.Grant.GrantId : null,
                GrantStartsAtUtc = r.Grant != null ? (DateTime?)r.Grant.StartsAtUtc : null,
                GrantExpiresAtUtc = r.Grant != null ? (DateTime?)r.Grant.ExpiresAtUtc : null
            });
        }
    }
}