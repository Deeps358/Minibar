namespace AlcoholService.Entities.ValueObjects.Groups
{
    public record GroupName
    {
        private GroupName()
        {
            // efcore
        }

        private GroupName(string nameRus, string nameEng)
        {
            NameRus = nameRus;
            NameEng = nameEng;
        }

        public string NameRus { get; } = string.Empty;

        public string NameEng { get; } = string.Empty;

        public static GroupName GetCurrent(string nameRus, string nameEng) => new(nameRus, nameEng);
    }
}