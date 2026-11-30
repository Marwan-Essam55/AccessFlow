using AccessFlow;
using AccessFlowAPI.Common;
using AccessFlowAPI.DTOs;
using AccessFlowAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AccessFlowAPI.Services
{
    public class AccessGrantService : IAccessGrantService
    {
        private readonly AppDbcontext _context;
        private readonly IAuditService _auditService;
        private readonly INotificationService _notificationService;

        public AccessGrantService(AppDbcontext context, IAuditService auditService, INotificationService notificationService)
        {
            _context = context;
            _auditService = auditService;
            _notificationService = notificationService;
        }

        public async Task<List<AccessGrantResponseDto>> GetMyGrantsAsync(int userId)
        {
            return await ProjectToDto(_context.AccessGrants
                .AsNoTracking()
                .Where(g => g.Request.RequestedByUserId == userId)
                .OrderByDescending(g => g.StartsAtUtc))
                .ToListAsync();
        }

        public async Task<List<AccessGrantResponseDto>> GetActiveGrantsAsync()
        {
            var now = DateTime.UtcNow;

            return await ProjectToDto(_context.AccessGrants
                .AsNoTracking()
                .Where(g => g.StartsAtUtc <= now && g.ExpiresAtUtc > now)
                .OrderBy(g => g.ExpiresAtUtc))
                .ToListAsync();
        }

        public async Task<ServiceResult<AccessGrantResponseDto>> RevokeAsync(int grantId, int actorUserId, bool isIt)
        {
            var grant = await _context.AccessGrants
                .Include(g => g.Request)
                    .ThenInclude(r => r.RequestedBy)
                .FirstOrDefaultAsync(g => g.GrantId == grantId);

            if (grant == null)
                return ServiceResult<AccessGrantResponseDto>.Fail("Access grant not found.", 404);

            // الـ IT يقدر يسحب أي صلاحية، أما المدير فيسحب لصالح موظفينه المباشرين بس
            if (!isIt && grant.Request.RequestedBy.ManagerId != actorUserId)
                return ServiceResult<AccessGrantResponseDto>.Fail(
                    "You are only authorized to revoke grants for your direct employees.", 403);

            var now = DateTime.UtcNow;
            if (grant.ExpiresAtUtc <= now)
                return ServiceResult<AccessGrantResponseDto>.Fail(
                    "This grant is already expired or revoked.", 400);

            grant.ExpiresAtUtc = now;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(grant.RequestId, actorUserId, AuditEventTypes.GrantRevoked);

            await _notificationService.NotifyUserAsync(
                grant.Request.RequestedByUserId,
                AuditEventTypes.GrantRevoked,
                $"Your access grant #{grant.GrantId} has been revoked.",
                new { grant.GrantId, grant.RequestId });

            var resultDto = await ProjectToDto(_context.AccessGrants
                .AsNoTracking()
                .Where(g => g.GrantId == grant.GrantId))
                .FirstAsync();

            return ServiceResult<AccessGrantResponseDto>.Ok(resultDto);
        }

        public async Task<bool> HasActiveGrantAsync(int userId, string resourceCode, string operation)
        {
            var now = DateTime.UtcNow;

            return await _context.AccessGrants
                .AsNoTracking()
                .AnyAsync(g =>
                    g.Request.RequestedByUserId == userId &&
                    g.Request.Status == AccessRequestStatus.Approved &&
                    g.Request.Permission.Resource.Code == resourceCode &&
                    g.Request.Permission.Operation == operation &&
                    g.StartsAtUtc <= now &&
                    g.ExpiresAtUtc > now);
        }

        private static IQueryable<AccessGrantResponseDto> ProjectToDto(IQueryable<AccessGrant> query)
        {
            return query.Select(g => new AccessGrantResponseDto
            {
                GrantId = g.GrantId,
                RequestId = g.RequestId,
                UserId = g.Request.RequestedByUserId,
                UserName = g.Request.RequestedBy.DisplayName,
                PermissionId = g.Request.PermissionId,
                ResourceCode = g.Request.Permission.Resource.Code,
                ResourceName = g.Request.Permission.Resource.Name,
                Operation = g.Request.Permission.Operation,
                ActivatedByName = g.ActivatedBy.DisplayName,
                StartsAtUtc = g.StartsAtUtc,
                ExpiresAtUtc = g.ExpiresAtUtc
            });
        }
    }
}