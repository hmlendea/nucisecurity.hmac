namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithPublicField
    {
        public string? IgnoredField;

        public string? Value { get; set; }
    }
}
