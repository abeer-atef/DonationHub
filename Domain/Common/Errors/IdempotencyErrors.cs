namespace Domain.Common.Errors;

public static class IdempotencyErrors
{
    public static readonly Error KeyReusedWithDifferentRequest =new("Idempotency.KeyReusedWithDifferentRequest",
        "The same Idempotency-Key was used with a different request body.",
        ErrorType.UnprocessableEntity);
}