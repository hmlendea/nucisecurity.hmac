namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class DerivedObjectWithOverriddenProperty : BaseObjectWithVirtualProperty
    {
        public override string? Value { get; set; }
    }
}
