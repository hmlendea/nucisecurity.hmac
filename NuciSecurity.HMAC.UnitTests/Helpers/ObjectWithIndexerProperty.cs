namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithIndexerProperty
    {
        private readonly string[] items = { "Value0" };

        public string this[int number] => items[number];
    }
}
