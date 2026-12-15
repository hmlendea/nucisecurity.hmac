namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithOrderedPropertiesDeclaredInReverse
    {
        [HmacOrder(2)]
        public string? Beta { get; set; }

        [HmacOrder(1)]
        public string? Alpha { get; set; }
    }
}
