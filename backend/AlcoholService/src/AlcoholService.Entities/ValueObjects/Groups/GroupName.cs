namespace AlcoholService.Entities.ValueObjects.Groups
{
    public record GroupName
    {
        private GroupName()
        {
            // efcore
        }

        private GroupName(string name)
        {
            Name = name;
        }

        public string Name { get; } = string.Empty;

        public static GroupName GetCurrent(string name) => new(name);
    }
}