namespace AlcoholService.Entities.ValueObjects.Groups
{
    public record GroupId
    {
        private GroupId()
        {
            // чтоб ефкор не ругался
        }

        private GroupId(Guid value)
        {
            Value = value;
        }

        public Guid Value { get; } = Guid.Empty;

        public static GroupId Create() => new(Guid.NewGuid());

        public static GroupId GetCurrent(Guid idFromDB) => new(idFromDB);
    }
}