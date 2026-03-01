namespace AlcoholService.Entities.ValueObjects.Alcohols
{
    public record AlcoABV
    {
        private AlcoABV()
        {
            // efcore
        }

        private AlcoABV(float strength)
        {
            Value = strength;
        }

        public float Value { get; }

        public static AlcoABV GetCurrent(float strength) => new(strength);
    }
}