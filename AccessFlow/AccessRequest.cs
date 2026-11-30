using Azure.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccessFlow
{
    public enum AccessRequestStatus
    {
        Pending,
        Approved,
        Rejected
    }
    public class AccessRequest
    {
        [Key]
        public int RequestId { get; set; }

        [ForeignKey(nameof(RequestedBy))]
        public int RequestedByUserId { get; set; }
        public User RequestedBy { get; set; } = null!;

        [ForeignKey(nameof(Permission))]
        public int PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;

        public int RequestedDurationDays { get; set; }
        public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(DecidedBy))]
        public int? DecidedByUserId { get; set; }
        public User? DecidedBy { get; set; }
        public DateTime? DecidedAtUtc { get; set; }

        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        public AccessRequestStatus Status { get; set; } = AccessRequestStatus.Pending;

        public AccessGrant? Grant { get; set; }

        public ICollection<AuditEvent> AuditEvents { get; set; } = new List<AuditEvent>();

    }
}
