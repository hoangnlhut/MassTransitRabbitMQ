using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.Usecases.Events
{
    public class SendSmsEventConsumerHander : IRequestHandler<DomainEvent.SmsNotification>
    {
        private readonly ILogger<SendSmsEventConsumerHander> _logger;
        public SendSmsEventConsumerHander(ILogger<SendSmsEventConsumerHander> logger)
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
