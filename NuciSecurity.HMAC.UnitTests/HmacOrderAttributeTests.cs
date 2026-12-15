using System;
using System.Reflection;

using NuciSecurity.HMAC.UnitTests.Helpers;

using NUnit.Framework;

namespace NuciSecurity.HMAC.UnitTests
{
    public sealed class HmacOrderAttributeTests
    {
        [Test]
        public void GivenTheHmacOrderAttribute_WhenInspected_ThenItTargetsPropertiesOnly()
        {
            AttributeUsageAttribute usage = typeof(HmacOrderAttribute)
                .GetCustomAttribute<AttributeUsageAttribute>()!;

            Assert.That(usage.ValidOn, Is.EqualTo(AttributeTargets.Property));
        }

        [Test]
        public void GivenTheHmacOrderAttribute_WhenInspected_ThenItUsesTheDefaultInheritance()
        {
            AttributeUsageAttribute usage = typeof(HmacOrderAttribute)
                .GetCustomAttribute<AttributeUsageAttribute>()!;

            Assert.That(usage.Inherited);
        }

        [Test]
        public void GivenTheHmacOrderAttribute_WhenInspected_ThenItAllowsMultipleApplications()
        {
            AttributeUsageAttribute usage = typeof(HmacOrderAttribute)
                .GetCustomAttribute<AttributeUsageAttribute>()!;

            Assert.That(usage.AllowMultiple, Is.False);
        }

        [Test]
        public void GivenTheHmacOrderAttribute_WhenInspected_ThenItIsASealClass()
        {
            Assert.That(typeof(HmacOrderAttribute).IsSealed);
        }

        [Test]
        public void GivenTheHmacOrderAttribute_WhenInspected_ThenItDerivesFromAttribute()
        {
            Assert.That(typeof(Attribute).IsAssignableFrom(typeof(HmacOrderAttribute)));
        }

        [Test]
        [TestCase(1)]
        [TestCase(-1)]
        [TestCase(int.MaxValue)]
        public void GivenAnOrderValue_WhenConstructingTheAttribute_ThenTheOrderIsExposed(int order)
        {
            HmacOrderAttribute attribute = new(order);

            Assert.That(attribute.Order, Is.EqualTo(order));
        }

        [Test]
        public void GivenTheOrderProperty_WhenInspected_ThenItIsReadOnly()
        {
            PropertyInfo property = typeof(HmacOrderAttribute).GetProperty(nameof(HmacOrderAttribute.Order))!;

            Assert.That(property.CanWrite, Is.False);
        }

        [Test]
        public void GivenTheHmacOrderAttribute_WhenAppliedToAProperty_ThenItIsDiscoverable()
        {
            PropertyInfo property = typeof(ObjectWithOrderAttributes)
                .GetProperty(nameof(ObjectWithOrderAttributes.Property1))!;

            HmacOrderAttribute attribute = property.GetCustomAttribute<HmacOrderAttribute>()!;

            Assert.That(attribute.Order, Is.EqualTo(1));
        }

        [Test]
        public void GivenAPropertyWithoutTheAttribute_WhenInspected_ThenNoAttributeIsPresent()
        {
            PropertyInfo property = typeof(ObjectWithAlphabeticalProperties)
                .GetProperty(nameof(ObjectWithAlphabeticalProperties.Alpha))!;

            Assert.That(property.GetCustomAttribute<HmacOrderAttribute>(), Is.Null);
        }

        [Test]
        public void GivenOrderedProperties_WhenGeneratingTheHmacToken_ThenTheOrderAffectsTheToken()
        {
            ObjectWithOrderAttributes ascending = new() { Property1 = "a", Property2 = "b" };
            ObjectWithDifferentOrderAttributes descending = new() { Property1 = "a", Property2 = "b" };

            Assert.That(
                HmacEncoder.GenerateToken(ascending, TestSharedSecret.Key),
                Is.Not.EqualTo(HmacEncoder.GenerateToken(descending, TestSharedSecret.Key)));
        }
    }
}
