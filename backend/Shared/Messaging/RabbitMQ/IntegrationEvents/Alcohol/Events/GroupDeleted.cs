namespace Messaging.RabbitMQ.IntegrationEvents.Alcohol.Events
{
    public record GroupDeleted(Guid GroupId,
        string Name,
        string Path);
}
