using System.Collections.Generic;

namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithValueTypeCollection
    {
        public List<NullableToStringStruct>? Collection { get; set; }
    }
}
