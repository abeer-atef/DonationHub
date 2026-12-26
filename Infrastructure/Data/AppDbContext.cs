using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using Infrastructure.Identity;
using Domain.Entities;
using Application.Interfaces;

namespace Infrastructure.Data
{

    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Donation> Donations => Set<Donation>();
        public DbSet<Campaign> Campaigns => Set<Campaign>();
        public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();
        public DbSet<PaymentAttempt> PaymentAttempts => Set<PaymentAttempt>();
        public DbSet<ProcessedStripeEvent> ProcessedStripeEvents => Set<ProcessedStripeEvent>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        IQueryable<Category> IAppDbContext.Categories => Categories;
        IQueryable<Campaign> IAppDbContext.Campaigns => Campaigns;
        IQueryable<RefreshToken> IAppDbContext.RefreshTokens => RefreshTokens;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
