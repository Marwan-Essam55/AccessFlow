using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccessFlow
{
    
    public class User: IdentityUser<int>
    {
        public int? ManagerId { get; set; }
        public string DisplayName { get; set; } = string.Empty;

        [ForeignKey(nameof(ManagerId))]
        public User? Manager { get; set; }
        public ICollection<User> Subordinates { get; set; } = new List<User>();

        [InverseProperty(nameof(AccessRequest.RequestedBy))]
        public ICollection<AccessRequest> SubmittedRequests { get; set; } = new List<AccessRequest>();

        [InverseProperty(nameof(AccessRequest.DecidedBy))]
        public ICollection<AccessRequest> DecidedRequests { get; set; } = new List<AccessRequest>();

        public ICollection<AccessGrant> ActivatedGrants { get; set; } = new List<AccessGrant>();

        public ICollection<AuditEvent> PerformedAuditEvents { get; set; } = new List<AuditEvent>();
    }
}
