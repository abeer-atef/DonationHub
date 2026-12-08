namespace Domain.Common.Errors;

public static class CommonErrors
{
    public static readonly Error RateLimited =
        new("Common.RateLimited", "Rate limit exceeded.", ErrorType.TooManyRequests);
}