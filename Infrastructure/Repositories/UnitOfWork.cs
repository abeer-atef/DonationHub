using Application.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context) => _context = context;

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _context.SaveChangesAsync(ct);

        public void SetOriginalRowVersion<T>(T entity, byte[] rowVersion) where T : class
        => _context.Entry(entity).Property("RowVersion").OriginalValue = rowVersion;
    }
}