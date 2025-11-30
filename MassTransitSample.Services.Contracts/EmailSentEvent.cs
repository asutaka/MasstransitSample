namespace MassTransitSample.Services.Contracts;

public record EmailSentEvent
{
    public Guid OrderId { get; init; }
    public DateTime SentAt { get; init; }
}
