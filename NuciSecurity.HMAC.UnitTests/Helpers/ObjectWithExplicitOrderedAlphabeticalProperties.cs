namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithExplicitOrderedAlphabeticalProperties
    {
        [HmacOrder(1)]
        public string? Alpha { get; set; }

        [HmacOrder(2)]
        public string? Beta { get; set; }
    }
}
