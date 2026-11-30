using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AccessFlow
{
    public class ResourceCategory
    {
        [Key]
        public int CategoryId { get; set; }
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Resource> Resources { get; set; } = new List<Resource>();
    }
}
