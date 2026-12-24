using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.Usecases.Events
{
    public class FaxNotificationConsumerHander : IRequestHandler<DomainEvent.FaxNotification>
    {
        private readonly ILogger<FaxNotificationConsumerHander> _logger;
        public FaxNotificationConsumerHander(ILogger<FaxNotificationConsumerHander> logger)
        {
            _logger = logger;
        }
        public Task Handle(DomainEvent.FaxNotification request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling fax notification event.");
            _logger.LogInformation("Sending fax to with request: {0}", request);
            return Task.CompletedTask;
        }
    }
}
