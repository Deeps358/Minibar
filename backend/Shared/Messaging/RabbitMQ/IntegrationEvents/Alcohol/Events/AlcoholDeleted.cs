namespace Messaging.RabbitMQ.IntegrationEvents.Alcohol.Events
{
    public record AlcoholDeleted(Guid AlcoholId, string Name, string NameEng);
}
