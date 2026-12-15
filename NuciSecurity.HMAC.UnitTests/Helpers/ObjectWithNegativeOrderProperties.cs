namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithNegativeOrderProperties
    {
        [HmacOrder(-1)]
        public string? Alpha { get; set; }

        [HmacOrder(0)]
        public string? Beta { get; set; }

        public string? Gamma { get; set; }
    }
}
