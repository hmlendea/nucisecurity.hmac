using System;

namespace NuciSecurity.HMAC.UnitTests.Helpers
{
    public readonly struct CustomValueType : IEquatable<CustomValueType>, IFormattable
    {
        private readonly string content;

        public CustomValueType(string content)
        {
            this.content = content;
        }

        public bool Equals(CustomValueType other) => content == other.content;

        public override bool Equals(object? obj) => obj is CustomValueType other && Equals(other);

        public override int GetHashCode() => content.GetHashCode();

        public string ToString(string? format, IFormatProvider? formatProvider) => ToString();

        public override string ToString() => content;
    }
}
