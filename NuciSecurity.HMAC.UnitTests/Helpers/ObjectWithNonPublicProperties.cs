namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithNonPublicProperties
    {
        internal string? InternalValue { get; set; }

        private string? PrivateValue { get; set; }

        public string? Value { get; set; }

        public string? Describe()
        {
            PrivateValue = Value;

            return Value + "|" + PrivateValue + "|" + InternalValue;
        }
    }
}
