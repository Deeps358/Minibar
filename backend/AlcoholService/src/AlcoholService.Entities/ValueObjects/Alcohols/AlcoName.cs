namespace AlcoholService.Entities.ValueObjects.Alcohols
{
    public record AlcoName
    {
        private AlcoName()
        {
            // efcore
        }

        private AlcoName(string name)
        {
            Value = name;
        }

        public string Value { get; } = string.Empty;

        public static AlcoName GetCurrent(string name) => new(name);
    }
}