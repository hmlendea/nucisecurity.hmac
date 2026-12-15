using System;
using System.Linq;
using System.Reflection;

using NuciSecurity.HMAC.UnitTests.Helpers;

using NUnit.Framework;

namespace NuciSecurity.HMAC.UnitTests
{
    public sealed class HmacIgnoreAttributeTests
    {
        [Test]
        public void GivenTheHmacIgnoreAttribute_WhenInspected_ThenItTargetsPropertiesOnly()
        {
            AttributeUsageAttribute usage = typeof(HmacIgnoreAttribute)
                .GetCustomAttribute<AttributeUsageAttribute>()!;

            Assert.That(usage.ValidOn, Is.EqualTo(AttributeTargets.Property));
        }

        [Test]
        public void GivenTheHmacIgnoreAttribute_WhenInspected_ThenItUsesTheDefaultInheritance()
        {
            AttributeUsageAttribute usage = typeof(HmacIgnoreAttribute)
                .GetCustomAttribute<AttributeUsageAttribute>()!;

            Assert.That(usage.Inherited);
        }

        [Test]
        public void GivenTheHmacIgnoreAttribute_WhenInspected_ThenItAllowsMultipleApplications()
        {
            AttributeUsageAttribute usage = typeof(HmacIgnoreAttribute)
                .GetCustomAttribute<AttributeUsageAttribute>()!;

            Assert.That(usage.AllowMultiple, Is.False);
        }

        [Test]
        public void GivenTheHmacIgnoreAttribute_WhenInspected_ThenItIsASealClass()
        {
            Assert.That(typeof(HmacIgnoreAttribute).IsSealed);
        }

        [Test]
        public void GivenTheHmacIgnoreAttribute_WhenInspected_ThenItDerivesFromAttribute()
        {
            Assert.That(typeof(Attribute).IsAssignableFrom(typeof(HmacIgnoreAttribute)));
        }

        [Test]
        public void GivenTheHmacIgnoreAttribute_WhenInspected_ThenItDeclaresNoMembers()
        {
            MemberInfo[] members = typeof(HmacIgnoreAttribute)
                .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(member => member.MemberType != MemberTypes.Constructor)
                .ToArray();

            Assert.That(members, Is.Empty);
        }

        [Test]
        public void GivenTheHmacIgnoreAttribute_WhenAppliedToAProperty_ThenItIsDiscoverable()
        {
            PropertyInfo property = typeof(ObjectWithIgnoreAttributes)
                .GetProperty(nameof(ObjectWithIgnoreAttributes.IgnoredProperty))!;

            Assert.That(property.GetCustomAttribute<HmacIgnoreAttribute>(), Is.Not.Null);
        }

        [Test]
        public void GivenAPropertyWithoutTheAttribute_WhenInspected_ThenNoAttributeIsPresent()
        {
            PropertyInfo property = typeof(ObjectWithIgnoreAttributes)
                .GetProperty(nameof(ObjectWithIgnoreAttributes.UsedProperty))!;

            Assert.That(property.GetCustomAttribute<HmacIgnoreAttribute>(), Is.Null);
        }

        [Test]
        public void GivenAnIgnoredProperty_WhenGeneratingTheHmacToken_ThenTheValueIsExcluded()
        {
            ObjectWithIgnoreAttributes ignoredValue = new() { UsedProperty = "Value", IgnoredProperty = "First" };
            ObjectWithIgnoreAttributes otherValue = new() { UsedProperty = "Value", IgnoredProperty = "Second" };

            Assert.That(
                HmacEncoder.GenerateToken(ignoredValue, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(otherValue, TestSharedSecret.Key)));
        }
    }
}
