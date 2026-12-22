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


        //Send Command BY using Ibus
        [HttpPost(Name = "publish-sms-notification")]
        public async Task<ActionResult> PublishSmsNotificationEvent()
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

            //need to know endpoint name to send command
            var endpoint = await _bus.GetSendEndpoint(new Uri($"queue:{}"));


            using var cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            await _publishEndpoint.Publish(smsNotificationEvent, cancellationTokenSource.Token);

            return Ok();
        }

        //Send Event BY using IPublishEndpoint
        [HttpPost(Name = "publish-email-notification")]
        public async Task<ActionResult> PublishEmailNotificationEvent()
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

        private static Uri Address<T>() => new Uri($"queue:{KebabCaseEndpointNameFormatter.Instance.SanitizeName(typeof(T).Name)}");
    }
}
