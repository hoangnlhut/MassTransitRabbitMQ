using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.Usecases.Events
{
    public class EmailNotificationConsumerHander : IRequestHandler<DomainEvent.EmailNotification>
    {
        private readonly ILogger<EmailNotificationConsumerHander> _logger;
        public EmailNotificationConsumerHander(ILogger<EmailNotificationConsumerHander> logger)
        {
            _logger = logger;
        }
        public Task Handle(DomainEvent.EmailNotification request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling email notification event.");
            _logger.LogInformation("Sending email to with request: {0}", request);
            return Task.CompletedTask;
        }
    }
}
