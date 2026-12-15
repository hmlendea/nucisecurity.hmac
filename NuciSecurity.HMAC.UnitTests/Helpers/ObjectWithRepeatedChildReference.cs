using System.Collections.Generic;

namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithRepeatedChildReference
    {
        public ObjectWithIgnoreAttributes? First { get; set; }

        public ObjectWithIgnoreAttributes? Second { get; set; }

        public List<ObjectWithIgnoreAttributes>? Collection { get; set; }
    }
}
