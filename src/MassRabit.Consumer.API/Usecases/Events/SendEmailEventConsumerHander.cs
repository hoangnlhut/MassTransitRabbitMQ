using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.Usecases.Events
{
    public class SendEmailEventConsumerHander : IRequestHandler<DomainEvent.EmailNotification>
    {
        private readonly ILogger<SendEmailEventConsumerHander> _logger;
        public SendEmailEventConsumerHander(ILogger<SendEmailEventConsumerHander> logger)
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
