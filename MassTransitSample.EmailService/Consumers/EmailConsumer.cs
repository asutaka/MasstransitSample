using MassTransit;
using MassTransitSample.Services.Contracts;
using Microsoft.Extensions.Logging;

namespace MassTransitSample.EmailService.Consumers;

public class EmailConsumer : IConsumer<SendEmailCommand>
{
    private readonly ILogger<EmailConsumer> _logger;

    public EmailConsumer(ILogger<EmailConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SendEmailCommand> context)
    {
        var command = context.Message;
        
        _logger.LogInformation("📧 Sending email for Order {OrderId}", command.OrderId);
        _logger.LogInformation("   To: {ToEmail}", command.ToEmail);
        _logger.LogInformation("   Subject: {Subject}", command.Subject);
        _logger.LogInformation("   Body: {Body}", command.Body);

        // Simulate email sending delay
        await Task.Delay(1000);

        _logger.LogInformation("✅ Email sent successfully for Order {OrderId}", command.OrderId);

        // Publish event to notify Saga that email was sent
        await context.Publish(new EmailSentEvent
        {
            OrderId = command.OrderId,
            SentAt = DateTime.UtcNow
        });
    }
}
