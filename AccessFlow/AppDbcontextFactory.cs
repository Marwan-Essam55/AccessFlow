using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AccessFlow
{
    public class AppDbcontextFactory : IDesignTimeDbContextFactory<AppDbcontext>
    {
        public AppDbcontext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbcontext>();
            optionsBuilder.UseSqlServer(ConnString.ConnectionString);

            return new AppDbcontext(optionsBuilder.Options);
        }
    }
}