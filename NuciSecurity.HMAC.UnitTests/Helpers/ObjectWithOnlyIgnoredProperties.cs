namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithOnlyIgnoredProperties
    {
        [HmacIgnore]
        public string? Value { get; set; }
    }
}
