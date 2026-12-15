using System.Collections.Generic;

namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public sealed class ObjectWithStringCollectionProperty
    {
        public List<string?>? Values { get; set; }
    }
}
