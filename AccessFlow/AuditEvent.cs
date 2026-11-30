using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccessFlow
{
    public class AuditEvent
    {
        [Key]
        public int AuditEventId { get; set; }

        [ForeignKey(nameof(Request))]
        public int RequestId { get; set; }
        public AccessRequest Request { get; set; } = null!;

        [ForeignKey(nameof(Actor))]
        public int ActorUserId { get; set; }
        public User Actor { get; set; } = null!; 

        public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string EventType { get; set; } = string.Empty;
    }
}
