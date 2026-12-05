namespace Domain.Entities;

public class ProcessedStripeEvent
{


    public string EventId { get; private set; }
    public string Type { get; private set; } = default!;
    public DateTime ProcessedAt { get; private set; }

    private ProcessedStripeEvent() { }

    public static ProcessedStripeEvent Create(string eventId, string type, DateTime nowUtc)
    {
        return new ProcessedStripeEvent
        {
            EventId = eventId,
            Type = type,
            ProcessedAt = nowUtc
        };
    }
}