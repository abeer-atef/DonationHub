using Domain.Entities;

namespace Application.Interfaces;

public interface IAppDbContext
{
    IQueryable<Category> Categories { get; }
    IQueryable<Campaign> Campaigns { get; }
    IQueryable<RefreshToken> RefreshTokens { get; }
}