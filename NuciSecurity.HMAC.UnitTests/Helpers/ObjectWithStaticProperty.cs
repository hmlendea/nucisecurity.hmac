namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithStaticProperty
    {
        public static string? Shared { get; set; }

        public string? Value { get; set; }
    }
}
