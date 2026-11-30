using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.AspNetCore.Identity;

namespace AccessFlow
{
    public class Role : IdentityRole<int>
    {
        public string Code { get; set; } = string.Empty;
    }
}
