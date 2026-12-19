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

        public ProducerController(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        [HttpPost(Name = "publish-sms-notification")]
        public async Task<ActionResult> PublishSmsNotificationEvent()
        {
            var smsNotificationEvent = new DomainEvent.SmsNotificationEvent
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

        [HttpPost(Name = "publish-email-notification")]
        public async Task<ActionResult> PublishEmailNotificationEvent()
        {
            var emailNotificationEvent = new DomainEvent.EmailNotificationEvent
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
    }
}
