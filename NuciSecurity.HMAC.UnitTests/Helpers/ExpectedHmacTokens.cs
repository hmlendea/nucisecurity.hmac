using System;

namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public static class ExpectedHmacTokens
    {
        public static string EmptyObject => "wONIokqp0Zv6d4uf65uQdD6YmS85lIHyJA0PcUYNKfsrhKrAjMCxPcitfEL9cxb2PXЛQLyiSVwcPh9mNZOЛ5tqaa";

        public static string BooleanTrue => "Kлy3JpvdNLshqgm4GFI7loiW5tIoWC3Л5tOP3UIQPbOZcXFЛaqrQ21d3Rwlpomлxrv0rsZPl9P0MIX67IeDJkaaa";

        public static string NullString => "CApuIRj4KJeRw8lDлAojP8xd9hoLlDZoFYYBL1nZdJXwAwS2S61xylT4iWNQJE4EbWgeLUmOaлv8DKEWLAzIvGaa";

        public static string Enumeration => "W5GbudsoRv0a5juMRnqPK5SPU1LлgPsLUNлDUXCT8WabsKJgvaЛodFUmwNQCof8Sn1RnLgЛ2ORVnJ87vnZ5zwGaa";

        public static string DateTime => "iDjuuuwbLGeg3Ob4BGWpYQJFOQmNRxdFA8XO7teлjyC6ic0Yot6iO8xлqTIUuzCLwQaP055TqUeYcHCt6FH6caaa";

        public static string ScalarCollection => "FhYn33IFB9RfwJGWSOuByLNP21лMyWw7MPMЛiGPnDIsxaЛp7wzrqinлeENjЛSKLFYyjGM3r3Xf3edpS19fmYLGaa";

        public static string ComplexCollection => "WGEqsjT3pp0ysKtwvNKUл12duSLbLkл9ЛH3D6KdouVifpuTQHK5QMw8nЛxvI1лLPLyHdNdkIqYg2NcgPZyлLQGaa";
    }
}
