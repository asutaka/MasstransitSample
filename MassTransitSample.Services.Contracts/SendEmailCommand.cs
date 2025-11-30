namespace MassTransitSample.Services.Contracts;

public record SendEmailCommand
{
    public Guid OrderId { get; init; }
    public string ToEmail { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;
}
