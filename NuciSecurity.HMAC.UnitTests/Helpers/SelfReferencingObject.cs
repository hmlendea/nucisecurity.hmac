namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class SelfReferencingObject
    {
        public SelfReferencingObject? Next { get; set; }

        public string? Value { get; set; }
    }
}
