using MassTransit;
using Microsoft.AspNetCore.Mvc;
using MassRabit.Contract.IntegrationEvents;
using MassRabit.Contract.Constants;

namespace MassRabit.Producer.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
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
            await _publishEndpoint.Publish(new DomainEvent.SmsNotificationEvent
            {
                Id = Guid.CreateVersion7(),
                TimeStamp = DateTimeOffset.UtcNow,
                Name = "Test SMS",
                Description = "This is a test sms notification",
                Type = NotificationType.sms,
                TransactionId = Guid.CreateVersion7()
            });

            return Ok();
        }
    }
}
