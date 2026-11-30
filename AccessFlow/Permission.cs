using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccessFlow
{
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }
        [ForeignKey(nameof(Resource))]
        public int ResourceId { get; set; }
        public Resource Resource { get; set; } = null!;
        [MaxLength(50)]
        public string Operation { get; set; } = string.Empty;
        public ICollection<AccessRequest> AccessRequests { get; set; } = new List<AccessRequest>();
    }
}
