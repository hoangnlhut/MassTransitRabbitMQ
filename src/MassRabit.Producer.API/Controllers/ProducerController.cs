using MassTransit;
using Microsoft.AspNetCore.Mvc;
using MassRabit.Contract.IntegrationEvents;
using MassRabit.Contract.Constants;

namespace MassRabit.Producer.API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class ProducerController : ControllerBase
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IBus _bus;

        public ProducerController(IPublishEndpoint publishEndpoint, IBus bus)
        {
            _publishEndpoint = publishEndpoint;
            _bus = bus;
        }


        //Send Event BY using IPublishEndpoint
        [HttpPost(Name = "publish-sms-notification")]
        public async Task<IActionResult> PublishSmsNotificationEvent()
        {
            var smsNotificationEvent = new DomainEvent.SmsNotification
            {
                Id = Guid.CreateVersion7(),
                TimeStamp = DateTimeOffset.UtcNow,
                Name = "Test SMS",
                Description = "This is a test sms notification",
                Type = NotificationType.sms,
                TransactionId = Guid.CreateVersion7()
            };


            using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await _publishEndpoint.Publish(smsNotificationEvent, cancellationTokenSource.Token);

            return Ok();
        }


        //Send Event fax BY using IPublishEndpoint
        [HttpPost(Name = "publish-fax-notification")]
        public async Task<IActionResult> PublishFaxNotificationEvent()
        {
            var faxNotificationEvent = new DomainEvent.FaxNotification
            {
                Id = Guid.CreateVersion7(),
                TimeStamp = DateTimeOffset.UtcNow,
                Name = "Test Fax",
                Description = "This is a test fax notification",
                Type = NotificationType.fax,
                TransactionId = Guid.CreateVersion7()
            };


            using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await _publishEndpoint.Publish(faxNotificationEvent, cancellationTokenSource.Token);

            return Ok();
        }

        //Send Event BY using IPublishEndpoint
        [HttpPost(Name = "publish-email-notification")]
        public async Task<IActionResult> PublishEmailNotificationEvent()
        {
            var emailNotificationEvent = new DomainEvent.EmailNotification
            {
                Id = Guid.CreateVersion7(),
                TimeStamp = DateTimeOffset.UtcNow,
                Name = "Test Email",
                Description = "This is a test email notification",
                Type = NotificationType.email,
                TransactionId = Guid.CreateVersion7()
            };

            using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await _publishEndpoint.Publish(emailNotificationEvent, cancellationTokenSource.Token);

            return Ok();
        }


        //Send Command bY IBus
        [HttpPost(Name = "send-notification")]
        public async Task<IActionResult> SendNotificationCommand()
        {
            var emailNotificationEvent = new Command.CommandSendNotification
            {
                Id = Guid.CreateVersion7(),
                TimeStamp = DateTimeOffset.UtcNow,
                Name = "Test Email Command",
                Description = "This is a test email notification Command",
                Type = NotificationType.email,
                TransactionId = Guid.CreateVersion7()
            };

            var endpoint = await _bus.GetSendEndpoint(Address<Command.CommandSendNotification>());

            using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await endpoint.Send(emailNotificationEvent, cancellationTokenSource.Token);

            return Ok();
        }

        private static Uri Address<T>() => new Uri($"queue:{KebabCaseEndpointNameFormatter.Instance.SanitizeName(typeof(T).Name)}");
    }
}
