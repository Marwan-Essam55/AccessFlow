using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AccessFlow
{
    public class AppDbcontext : IdentityDbContext<User, Role, int>
    {
        public AppDbcontext()
        {
        }
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            if (!builder.IsConfigured)
            {
                builder.UseSqlServer(ConnString.ConnectionString);
            }
        }

        public DbSet<ResourceCategory> ResourceCategories { get; set; } = null!;
        public DbSet<Resource> Resources { get; set; } = null!;
        public DbSet<Permission> Permissions { get; set; } = null!;
        public DbSet<AccessRequest> AccessRequests { get; set; } = null!;
        public DbSet<AccessGrant> AccessGrants { get; set; } = null!;
        public DbSet<AuditEvent> AuditEvents { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Role>()
                .HasIndex(r => r.Code)
                .IsUnique();

            builder.Entity<Resource>()
                .HasIndex(r => r.Code)
                .IsUnique();

            builder.Entity<Permission>()
                .HasIndex(p => new { p.ResourceId, p.Operation })
                .IsUnique();

            builder.Entity<AccessGrant>()
                .HasIndex(g => g.RequestId)
                .IsUnique();

            builder.Entity<AccessRequest>()
                .Property(r => r.Status)
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Entity<User>()
                .HasOne(u => u.Manager)
                .WithMany(u => u.Subordinates)
                .HasForeignKey(u => u.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AccessRequest>()
                .HasOne(r => r.RequestedBy)
                .WithMany(u => u.SubmittedRequests)
                .HasForeignKey(r => r.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AccessRequest>()
                .HasOne(r => r.DecidedBy)
                .WithMany(u => u.DecidedRequests)
                .HasForeignKey(r => r.DecidedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AccessGrant>()
                .HasOne(g => g.Request)
                .WithOne(r => r.Grant)
                .HasForeignKey<AccessGrant>(g => g.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AccessGrant>()
                .HasOne(g => g.ActivatedBy)
                .WithMany(u => u.ActivatedGrants)
                .HasForeignKey(g => g.ActivatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AuditEvent>()
                .HasOne(e => e.Request)
                .WithMany(r => r.AuditEvents)
                .HasForeignKey(e => e.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AuditEvent>()
                .HasOne(e => e.Actor)
                .WithMany(u => u.PerformedAuditEvents)
                .HasForeignKey(e => e.ActorUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}