using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccessFlow
{
    public class AccessGrant
    {
        [Key]
        public int GrantId { get; set; }

        [ForeignKey(nameof(Request))]
        public int RequestId { get; set; }
        public AccessRequest Request { get; set; } = null!;

        [ForeignKey(nameof(ActivatedBy))]
        public int ActivatedByUserId { get; set; }
        public User ActivatedBy { get; set; } = null!;

        public DateTime StartsAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
    }
}
