namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithDuplicateOrderProperties
    {
        [HmacOrder(1)]
        public string? Beta { get; set; }

        [HmacOrder(1)]
        public string? Alpha { get; set; }
    }
}
