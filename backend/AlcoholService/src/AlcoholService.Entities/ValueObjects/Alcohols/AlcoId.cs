namespace AlcoholService.Entities.ValueObjects.Alcohols
{
    public record AlcoId
    {
        private AlcoId()
        {
            // чтоб ефкор не ругался
        }

        private AlcoId(Guid value)
        {
            Value = value;
        }

        public Guid Value { get; } = Guid.Empty;

        public static AlcoId Create() => new(Guid.NewGuid());

        public static AlcoId GetCurrent(Guid idFromDB) => new(idFromDB);
    }
}