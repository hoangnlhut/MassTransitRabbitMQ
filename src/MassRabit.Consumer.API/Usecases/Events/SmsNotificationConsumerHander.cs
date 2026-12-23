using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.Usecases.Events
{
    public class SmsNotificationConsumerHander : IRequestHandler<DomainEvent.SmsNotification>
    {
        private readonly ILogger<SmsNotificationConsumerHander> _logger;
        public SmsNotificationConsumerHander(ILogger<SmsNotificationConsumerHander> logger)
        {
            _logger = logger;
        }
        public Task Handle(DomainEvent.SmsNotification request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling SMS notification event.");
            _logger.LogInformation("Sending SMS to with request: {0}", request);
            return Task.CompletedTask;
        }
    }
}
