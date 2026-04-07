namespace Messaging.RabbitMQ.IntegrationEvents.Alcohol
{
    public static class AlcoholEventsRouting
    {
        public const string EXCHANGE = "alcohol-events";

        public static class RoutingKeys
        {
            public const string ALCOHOL_EVENTS = "alcohol.*";
            public const string GROUPS_EVENTS = "group.*";

            public static string AlcoholCreated => "alcohol.created";

            public static string AlcoholDeleted => "alcohol.deleted";

            public static string GroupCreated => "group.created";

            public static string GroupDeleted => "group.deleted";
        }
    }
}
