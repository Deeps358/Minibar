namespace Messaging.RabbitMQ.IntegrationEvents.Alcohol.Events
{
    public record GroupCreated(
        Guid GroupId,
        string Name,
        string Path);
}
