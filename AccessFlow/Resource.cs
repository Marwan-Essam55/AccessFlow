using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccessFlow
{
    public class Resource
    {
        [Key]
        public int ResourceId { get; set; }
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string Code { get; set; } = string.Empty;
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        public ResourceCategory Category { get; set; }
        public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    }
}
