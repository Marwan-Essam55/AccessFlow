using System.ComponentModel.DataAnnotations;
using AccessFlow;

namespace AccessFlowAPI.DTOs.AccessRequests
{
    public class CreateAccessRequestDto
    {
        [Required]
        public int PermissionId { get; set; }

        [Required, StringLength(1000, MinimumLength = 5)]
        public string Reason { get; set; } = string.Empty;

        [Range(1, 365)]
        public int RequestedDurationDays { get; set; } = 7;
    }

    public class RequestDecisionDto
    {
        public bool Approve { get; set; }
    }

    public class AccessRequestResponseDto
    {
        public int RequestId { get; set; }
        public string Status { get; set; } = string.Empty;

        public string Stage => Status switch
        {
            nameof(AccessRequestStatus.Pending) => "PendingManager",
            nameof(AccessRequestStatus.Approved) => IsActivated ? "Provisioned" : "PendingIT",
            nameof(AccessRequestStatus.Rejected) => "Rejected",
            _ => Status
        };

        public string Reason { get; set; } = string.Empty;
        public int RequestedDurationDays { get; set; }
        public DateTime RequestedAtUtc { get; set; }

        public int RequesterId { get; set; }
        public string RequesterName { get; set; } = string.Empty;

        public int PermissionId { get; set; }
        public string ResourceName { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;

        public string? DecidedByName { get; set; }
        public DateTime? DecidedAtUtc { get; set; }

        public bool IsActivated { get; set; }
        public int? GrantId { get; set; }
        public DateTime? GrantStartsAtUtc { get; set; }
        public DateTime? GrantExpiresAtUtc { get; set; }
    }
}