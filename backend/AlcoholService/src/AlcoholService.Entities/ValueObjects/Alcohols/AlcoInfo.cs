namespace AlcoholService.Entities.ValueObjects.Alcohols
{
    public record AlcoInfo
    {
        private AlcoInfo()
        {
            // efcore
        }

        private AlcoInfo(string brand, string? origin, string? spill, float? price)
        {
            Brand = brand;
            Country_Origin = origin;
            Country_Spill = spill;
            Price = price;
        }

        public string Brand { get; } = string.Empty;

        public string? Country_Origin { get; } = string.Empty;

        public string? Country_Spill { get; } = string.Empty;

        public float? Price { get; }

        public static AlcoInfo GetCurrent(string brand, string? origin, string? spill, float? price) => new(brand, origin, spill, price);
    }
}