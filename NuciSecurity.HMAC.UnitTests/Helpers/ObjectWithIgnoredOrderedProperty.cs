namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithIgnoredOrderedProperty
    {
        [HmacIgnore]
        [HmacOrder(1)]
        public string? OrderedButIgnored { get; set; }

        public string? Value { get; set; }
    }
}
