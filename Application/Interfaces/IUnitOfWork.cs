namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        void SetOriginalRowVersion<T>(T entity, byte[] rowVersion) where T : class;

    }
}