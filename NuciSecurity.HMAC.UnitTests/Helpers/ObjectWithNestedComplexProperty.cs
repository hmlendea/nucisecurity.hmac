using System.Collections.Generic;

namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithNestedComplexProperty
    {
        public string? Name { get; set; }

        public ObjectWithCollectionProperties? Nested { get; set; }
    }
}
