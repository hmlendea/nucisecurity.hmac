using System.Collections.Generic;

namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithNullableComplexCollection
    {
        public List<ObjectWithIgnoreAttributes?>? Collection { get; set; }
    }
}
