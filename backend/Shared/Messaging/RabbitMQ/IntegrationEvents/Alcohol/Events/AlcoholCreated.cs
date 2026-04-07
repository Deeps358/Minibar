namespace Messaging.RabbitMQ.IntegrationEvents.Alcohol.Events
{
    public record AlcoholCreated(Guid AlcoholId, string Name, string NameEng);
}
