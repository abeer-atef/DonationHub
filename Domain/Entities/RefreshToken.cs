namespace Domain.Entities;

public class RefreshToken
{

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public Guid? ReplacedByTokenId { get; private set; }

    private RefreshToken() { }

    public static RefreshToken Create(
        Guid userId,
        string tokenHash,
        DateTime expiresAt,
        DateTime nowUtc)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            CreatedAt = nowUtc,
            ExpiresAt = expiresAt
        };
    }

    public void Revoke(DateTime nowUtc, Guid? replacedByTokenId = null)
    {
        RevokedAt = nowUtc;
        ReplacedByTokenId = replacedByTokenId;
    }

    public bool IsActive(DateTime nowUtc)
    => RevokedAt is null && ExpiresAt > nowUtc;


    public void ReplaceWith(Guid newTokenId, DateTime nowUtc)
    {
        Revoke(nowUtc);
        ReplacedByTokenId = newTokenId;
    }
}