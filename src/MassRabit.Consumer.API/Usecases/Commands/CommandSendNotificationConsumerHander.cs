using MassRabit.Contract.IntegrationEvents;
using MediatR;

namespace MassRabit.Consumer.API.Usecases.Commands
{
    public class CommandSendNotificationConsumerHander : IRequestHandler<Command.CommandSendNotification>
    {
        private readonly ILogger<CommandSendNotificationConsumerHander> _logger;
        public CommandSendNotificationConsumerHander(ILogger<CommandSendNotificationConsumerHander  > logger)
        {
            _logger = logger;
        }
        public Task Handle(Command.CommandSendNotification request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling COMMAND send notification.");
            _logger.LogInformation("COMMAND Sending email to with request: {0}", request);
            return Task.CompletedTask;
        }
    }
}
