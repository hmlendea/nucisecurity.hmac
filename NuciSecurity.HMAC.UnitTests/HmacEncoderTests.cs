using System;

using NuciSecurity.HMAC.UnitTests.Helpers;

using NUnit.Framework;

namespace NuciSecurity.HMAC.UnitTests
{
    public sealed class HmacEncoderTests
    {
        [Test]
        [TestCase("ThisWillBeUsed", "ThisWillNot", "nWVxAwKhNBл0bbQBLHSatlFgoahLhFCl7A3SGCjJd7lzCLyguP8qY3LeB4dADxH3PLIudyC0O83kAbлm6w0jrqaa")]
        [TestCase("ThisWillBeUsed", "ThisWillStillNotBeUsed", "nWVxAwKhNBл0bbQBLHSatlFgoahLhFCl7A3SGCjJd7lzCLyguP8qY3LeB4dADxH3PLIudyC0O83kAbлm6w0jrqaa")]
        [TestCase("UsedPropertyValue", "IgnoredPropertyValue", "bOE1GTNnлCHpлazhWTxQ2ibMxaHVI57zCX7rBfrIUM4jFFnXIYDuo6rhCQoxAoDtuZK6RLAoGEw9aYYVArFIoqaa")]
        [TestCase("UsedPropertyValue", "WhateverValueYay", "bOE1GTNnлCHpлazhWTxQ2ibMxaHVI57zCX7rBfrIUM4jFFnXIYDuo6rhCQoxAoDtuZK6RLAoGEw9aYYVArFIoqaa")]
        public void GivenAnObjectWithIgnoreAttributes_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned(
            string usedPropertyValue,
            string ignoredPropertyValue,
            string expectedHmacToken)
        {
            ObjectWithIgnoreAttributes obj = new()
            {
                UsedProperty = usedPropertyValue,
                IgnoredProperty = ignoredPropertyValue
            };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(expectedHmacToken));
        }

        [Test]
        [TestCase("prop1", "prop2")]
        [TestCase("123", "456")]
        public void GivenAnObjectWithOrderAttributes_WhenGeneratingTheHmacToken_ThenTheTokenWillDifferIfTheOrderIsChanged(
            string property1,
            string property2)
        {
            ObjectWithOrderAttributes obj1 = new()
            {
                Property1 = property1,
                Property2 = property2
            };
            ObjectWithDifferentOrderAttributes obj2 = new()
            {
                Property1 = property1,
                Property2 = property2
            };

            string token1 = HmacEncoder.GenerateToken(obj1, TestSharedSecret.Key);
            string token2 = HmacEncoder.GenerateToken(obj2, TestSharedSecret.Key);

            Assert.That(token1, Is.Not.EqualTo(token2));
        }

        [Test]
        public void GivenAnObjectWithCollectionProperties_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned()
        {
            ObjectWithCollectionProperties obj = new()
            {
                Collection =
                [
                    new() { UsedProperty = "Value1", IgnoredProperty = "Ignored1" },
                    new() { UsedProperty = "Value2", IgnoredProperty = "Ignored2" }
                ],
                Text = "Some text"
            };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.ComplexCollection));
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenTwoEquivalentObjects_WhenGeneratingTheHmacToken_ThenTheTokensAreIdentical(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes first = new() { UsedProperty = "SameValue", IgnoredProperty = "one" };
            ObjectWithIgnoreAttributes second = new() { UsedProperty = "SameValue", IgnoredProperty = "two" };

            string firstToken = HmacEncoder.GenerateToken(first, sharedSecretKey);
            string secondToken = HmacEncoder.GenerateToken(second, sharedSecretKey);

            Assert.That(firstToken, Is.EqualTo(secondToken));
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenTheSameObject_WhenGeneratingTheHmacTokenTwice_ThenTheTokensAreIdentical(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "StableValue" };

            string firstToken = HmacEncoder.GenerateToken(obj, sharedSecretKey);
            string secondToken = HmacEncoder.GenerateToken(obj, sharedSecretKey);

            Assert.That(firstToken, Is.EqualTo(secondToken));
        }

        [Test]
        [TestCase("TestPassword!", "NucileRullz!")]
        [TestCase("Silver56", "stayback123")]
        public void GivenTwoSharedSecretKeys_WhenGeneratingTheHmacToken_ThenTheTokensDiffer(string firstKey, string secondKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            string firstToken = HmacEncoder.GenerateToken(obj, firstKey);
            string secondToken = HmacEncoder.GenerateToken(obj, secondKey);

            Assert.That(firstToken, Is.Not.EqualTo(secondToken));
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenTwoObjectsDifferingInValue_WhenGeneratingTheHmacToken_ThenTheTokensDiffer(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes first = new() { UsedProperty = "Value1" };
            ObjectWithIgnoreAttributes second = new() { UsedProperty = "Value2" };

            string firstToken = HmacEncoder.GenerateToken(first, sharedSecretKey);
            string secondToken = HmacEncoder.GenerateToken(second, sharedSecretKey);

            Assert.That(firstToken, Is.Not.EqualTo(secondToken));
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenAnObject_WhenGeneratingTheHmacToken_ThenTheTokenHasEightyEightCharacters(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            string token = HmacEncoder.GenerateToken(obj, sharedSecretKey);

            Assert.That(token, Has.Length.EqualTo(88));
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenAnObject_WhenGeneratingTheHmacToken_ThenTheTokenContainsNoBase64Padding(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            string token = HmacEncoder.GenerateToken(obj, sharedSecretKey);

            Assert.That(token, Does.Not.Contain("="));
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenAnObject_WhenGeneratingTheHmacToken_ThenTheTokenContainsNoStandardBase64Symbols(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            string token = HmacEncoder.GenerateToken(obj, sharedSecretKey);

            Assert.That(token, Does.Not.Contain("/"));
            Assert.That(token, Does.Not.Contain("+"));
        }

        [Test]
        public void GivenANullObject_WhenGeneratingTheHmacToken_ThenAnArgumentNullExceptionIsThrown()
        {
            ObjectWithIgnoreAttributes? obj = null;

            Assert.That(
                () => HmacEncoder.GenerateToken(obj!, TestSharedSecret.Key),
                Throws.ArgumentNullException);
        }

        [Test]
        public void GivenANullSharedSecretKey_WhenGeneratingTheHmacToken_ThenAnArgumentNullExceptionIsThrown()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(
                () => HmacEncoder.GenerateToken(obj, null!),
                Throws.ArgumentNullException);
        }

        [Test]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankSharedSecretKey_WhenGeneratingTheHmacToken_ThenAnArgumentExceptionIsThrown(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(
                () => HmacEncoder.GenerateToken(obj, sharedSecretKey),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenAnInvalidSharedSecretKey_WhenGeneratingTheHmacToken_ThenTheExceptionNamesTheSecret(string? sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            ArgumentException exception = Assert.Catch<ArgumentException>(
                () => HmacEncoder.GenerateToken(obj, sharedSecretKey!))!;

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenANullObject_WhenGeneratingTheHmacToken_ThenTheExceptionNamesTheObject()
        {
            ObjectWithIgnoreAttributes? obj = null;

            ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
                () => HmacEncoder.GenerateToken(obj!, TestSharedSecret.Key))!;

            Assert.That(exception.ParamName, Is.EqualTo("obj"));
        }

        [Test]
        public void GivenAnObjectWithNoProperties_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned()
        {
            ObjectWithNoProperties obj = new();

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.EmptyObject));
        }

        [Test]
        public void GivenAnObjectWithOnlyIgnoredProperties_WhenGeneratingTheHmacToken_ThenTheTokenMatchesAnEmptyObject()
        {
            ObjectWithOnlyIgnoredProperties obj = new() { Value = "AnyValue" };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.EmptyObject));
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public void GivenAnObjectWithABooleanProperty_WhenGeneratingTheHmacToken_ThenTheBooleanIsLowercased(bool boolValue)
        {
            ObjectWithBooleanProperty objectWithBoolean = new() { Value = boolValue };
            ObjectWithNullableStringProperty objectWithString = new()
            {
                Value = boolValue.ToString().ToLowerInvariant()
            };

            Assert.That(
                HmacEncoder.GenerateToken(objectWithBoolean, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(objectWithString, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithABooleanProperty_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned()
        {
            ObjectWithBooleanProperty obj = new() { Value = true };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.BooleanTrue));
        }

        [Test]
        public void GivenAnObjectWithANullStringProperty_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned()
        {
            ObjectWithNullableStringProperty obj = new() { Value = null };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.NullString));
        }

        [Test]
        public void GivenANullStringProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesTheEmptyValueMarker()
        {
            ObjectWithNullableStringProperty nullValue = new() { Value = null };
            ObjectWithNullableStringProperty markerValue = new() { Value = "|#EmptyValue#|" };

            Assert.That(
                HmacEncoder.GenerateToken(nullValue, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(markerValue, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAnEnumerationProperty_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned()
        {
            ObjectWithEnumerationProperty obj = new() { Value = SampleEnumeration.Pending };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.Enumeration));
        }

        [Test]
        public void GivenAnEnumerationProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesItsName()
        {
            ObjectWithEnumerationProperty enumerationValue = new() { Value = SampleEnumeration.Pending };
            ObjectWithNullableStringProperty nameValue = new() { Value = "Pending" };

            Assert.That(
                HmacEncoder.GenerateToken(enumerationValue, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(nameValue, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithADateTimeProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesTheRoundTripFormat()
        {
            DateTime dateTimeValue = new(2012, 9, 5, 8, 15, 30, DateTimeKind.Utc);

            ObjectWithDateTimeProperty objectWithDateTime = new() { Value = dateTimeValue };
            ObjectWithNullableStringProperty objectWithString = new() { Value = dateTimeValue.ToString("O") };

            Assert.That(
                HmacEncoder.GenerateToken(objectWithDateTime, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(objectWithString, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithADateTimeProperty_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned()
        {
            ObjectWithDateTimeProperty obj = new()
            {
                Value = new DateTime(2012, 9, 5, 8, 15, 30, DateTimeKind.Utc)
            };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.DateTime));
        }

        [Test]
        [TestCase(42)]
        [TestCase(613)]
        public void GivenAnObjectWithAnIntegerProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesItsStringForm(int number)
        {
            ObjectWithIntegerProperty objectWithInteger = new() { Value = number };
            ObjectWithNullableStringProperty objectWithString = new() { Value = number.ToString() };

            Assert.That(
                HmacEncoder.GenerateToken(objectWithInteger, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(objectWithString, TestSharedSecret.Key)));
        }

        [Test]
        [TestCase(2048L)]
        [TestCase(4096L)]
        public void GivenAnObjectWithALongProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesItsStringForm(long number)
        {
            ObjectWithLongProperty objectWithLong = new() { Value = number };
            ObjectWithNullableStringProperty objectWithString = new() { Value = number.ToString() };

            Assert.That(
                HmacEncoder.GenerateToken(objectWithLong, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(objectWithString, TestSharedSecret.Key)));
        }

        [Test]
        [TestCase(3.14)]
        [TestCase(6.13)]
        public void GivenAnObjectWithADoubleProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesItsStringForm(double number)
        {
            ObjectWithDoubleProperty objectWithDouble = new() { Value = number };
            ObjectWithNullableStringProperty objectWithString = new() { Value = number.ToString() };

            Assert.That(
                HmacEncoder.GenerateToken(objectWithDouble, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(objectWithString, TestSharedSecret.Key)));
        }

        [Test]
        [TestCase(6.13f)]
        [TestCase(8.73f)]
        public void GivenAnObjectWithAFloatProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesItsStringForm(float number)
        {
            ObjectWithFloatProperty objectWithFloat = new() { Value = number };
            ObjectWithNullableStringProperty objectWithString = new() { Value = number.ToString() };

            Assert.That(
                HmacEncoder.GenerateToken(objectWithFloat, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(objectWithString, TestSharedSecret.Key)));
        }

        [Test]
        [TestCase(8.73)]
        [TestCase(61.3)]
        public void GivenAnObjectWithADecimalProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesItsStringForm(decimal number)
        {
            ObjectWithDecimalProperty objectWithDecimal = new() { Value = number };
            ObjectWithNullableStringProperty objectWithString = new() { Value = number.ToString() };

            Assert.That(
                HmacEncoder.GenerateToken(objectWithDecimal, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(objectWithString, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAValueTypeProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesTheEmptyValueMarker()
        {
            ObjectWithValueTypeProperty valueTypeObject = new() { Value = default };
            ObjectWithNullableStringProperty markerObject = new() { Value = "|#EmptyValue#|" };

            Assert.That(
                HmacEncoder.GenerateToken(valueTypeObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(markerObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithACustomValueTypeProperty_WhenGeneratingTheHmacToken_ThenTheTokenMatchesItsToStringForm()
        {
            ObjectWithCustomValueType customValueObject = new() { Amount = new CustomValueType("TestValue") };
            ObjectWithNullableStringProperty stringObject = new() { Value = "TestValue" };

            Assert.That(
                HmacEncoder.GenerateToken(customValueObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(stringObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAPublicField_WhenGeneratingTheHmacToken_ThenTheFieldIsExcluded()
        {
            ObjectWithPublicField fieldObject = new() { Value = "KeptValue", IgnoredField = "FieldValue" };
            ObjectWithNullableStringProperty propertyObject = new() { Value = "KeptValue" };

            Assert.That(
                HmacEncoder.GenerateToken(fieldObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(propertyObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAStaticProperty_WhenGeneratingTheHmacToken_ThenTheStaticPropertyIsExcluded()
        {
            ObjectWithStaticProperty.Shared = "FirstStaticValue";
            string firstToken = HmacEncoder.GenerateToken(
                new ObjectWithStaticProperty { Value = "InstanceValue" },
                TestSharedSecret.Key);

            ObjectWithStaticProperty.Shared = "SecondStaticValue";
            string secondToken = HmacEncoder.GenerateToken(
                new ObjectWithStaticProperty { Value = "InstanceValue" },
                TestSharedSecret.Key);

            Assert.That(firstToken, Is.EqualTo(secondToken));
        }

        [Test]
        public void GivenAnObjectWithNonPublicProperties_WhenGeneratingTheHmacToken_ThenOnlyPublicPropertiesAreIncluded()
        {
            ObjectWithNonPublicProperties nonPublicObject = new() { Value = "KeptValue", InternalValue = "internal" };
            ObjectWithNullableStringProperty propertyObject = new() { Value = "KeptValue" };

            Assert.That(
                HmacEncoder.GenerateToken(nonPublicObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(propertyObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAGetterOnlyProperty_WhenGeneratingTheHmacToken_ThenTheComputedValueIsIncluded()
        {
            ObjectWithGetterOnlyProperty getterObject = new();
            ObjectWithNullableStringProperty propertyObject = new() { Value = "FixedValue" };

            Assert.That(
                HmacEncoder.GenerateToken(getterObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(propertyObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithANullCollection_WhenGeneratingTheHmacToken_ThenTheTokenMatchesTheEmptyValueMarker()
        {
            ObjectWithStringCollectionProperty collectionObject = new() { Values = null };
            ObjectWithNullableStringProperty markerObject = new() { Value = "|#EmptyValue#|" };

            Assert.That(
                HmacEncoder.GenerateToken(collectionObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(markerObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAnEmptyCollection_WhenGeneratingTheHmacToken_ThenTheTokenMatchesAnEmptyStringValue()
        {
            ObjectWithStringCollectionProperty collectionObject = new() { Values = [] };
            ObjectWithNullableStringProperty stringObject = new() { Value = string.Empty };

            Assert.That(
                HmacEncoder.GenerateToken(collectionObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(stringObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAScalarCollection_WhenGeneratingTheHmacToken_ThenTheExpectedValueIsReturned()
        {
            ObjectWithStringCollectionProperty obj = new() { Values = ["a", null, "b"] };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(ExpectedHmacTokens.ScalarCollection));
        }

        [Test]
        public void GivenAScalarCollectionWithANullElement_WhenGeneratingTheHmacToken_ThenTheElementMatchesTheEmptyValueMarker()
        {
            ObjectWithStringCollectionProperty nullElement = new() { Values = ["a", null, "b"] };
            ObjectWithStringCollectionProperty markerElement = new() { Values = ["a", "|#EmptyValue#|", "b"] };

            Assert.That(
                HmacEncoder.GenerateToken(nullElement, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(markerElement, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAScalarCollection_WhenGeneratingTheHmacToken_ThenTheOrderChangesTheToken()
        {
            ObjectWithStringCollectionProperty forward = new() { Values = ["a", "b"] };
            ObjectWithStringCollectionProperty reversed = new() { Values = ["b", "a"] };

            Assert.That(
                HmacEncoder.GenerateToken(forward, TestSharedSecret.Key),
                Is.Not.EqualTo(HmacEncoder.GenerateToken(reversed, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithANonGenericCollection_WhenGeneratingTheHmacToken_ThenTheTokenIsDeterministic()
        {
            System.Collections.ArrayList first = ["a", "b"];
            System.Collections.ArrayList second = ["a", "b"];

            string firstToken = HmacEncoder.GenerateToken(
                new ObjectWithNonGenericCollection { Collection = first },
                TestSharedSecret.Key);
            string secondToken = HmacEncoder.GenerateToken(
                new ObjectWithNonGenericCollection { Collection = second },
                TestSharedSecret.Key);

            Assert.That(firstToken, Is.EqualTo(secondToken));
        }

        [Test]
        public void GivenAnObjectWithAComplexCollection_WhenGeneratingTheHmacToken_ThenTheTokenIsRecursive()
        {
            ObjectWithCollectionProperties obj = new()
            {
                Collection =
                [
                    new() { UsedProperty = "Value1", IgnoredProperty = "Ignored1" },
                    new() { UsedProperty = "Value2", IgnoredProperty = "Ignored2" }
                ],
                Text = "Some text"
            };
            ObjectWithCollectionProperties reordered = new()
            {
                Text = "Some text",
                Collection =
                [
                    new() { UsedProperty = "Value1", IgnoredProperty = "DifferentIgnore1" },
                    new() { UsedProperty = "Value2", IgnoredProperty = "DifferentIgnore2" }
                ]
            };

            Assert.That(
                HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(reordered, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAComplexCollectionWithANullElement_WhenGeneratingTheHmacToken_ThenTheTokenIsGenerated()
        {
            ObjectWithNullableComplexCollection obj = new()
            {
                Collection = [new() { UsedProperty = "Value1" }, null]
            };

            string token = HmacEncoder.GenerateToken(obj, TestSharedSecret.Key);

            Assert.That(token, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void GivenAComplexCollectionWithANullElement_WhenGeneratingTheHmacToken_ThenTheNullDiffersFromAValue()
        {
            ObjectWithNullableComplexCollection nullElement = new() { Collection = [null] };
            ObjectWithNullableComplexCollection valuedElement = new()
            {
                Collection = [new() { UsedProperty = "Value" }]
            };

            Assert.That(
                HmacEncoder.GenerateToken(nullElement, TestSharedSecret.Key),
                Is.Not.EqualTo(HmacEncoder.GenerateToken(valuedElement, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAValueTypeCollection_WhenGeneratingTheHmacToken_ThenTheNullStringMatchesTheEmptyValueMarker()
        {
            ObjectWithValueTypeCollection valueTypeObject = new() { Collection = [default] };
            ObjectWithNullableStringProperty markerObject = new() { Value = "|#EmptyValue#|" };

            Assert.That(
                HmacEncoder.GenerateToken(valueTypeObject, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(markerObject, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAValueTypeCollection_WhenGeneratingTheHmacToken_ThenEachElementIsSignificant()
        {
            ObjectWithValueTypeCollection singleElement = new() { Collection = [default] };
            ObjectWithValueTypeCollection twoElements = new() { Collection = [default, default] };

            Assert.That(
                HmacEncoder.GenerateToken(singleElement, TestSharedSecret.Key),
                Is.Not.EqualTo(HmacEncoder.GenerateToken(twoElements, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithANestedComplexProperty_WhenGeneratingTheHmacToken_ThenTheTokenIsDeterministic()
        {
            ObjectWithNestedComplexProperty first = new()
            {
                Name = "OuterName",
                Nested = new() { Text = "InnerText" }
            };
            ObjectWithNestedComplexProperty second = new()
            {
                Name = "OuterName",
                Nested = new() { Text = "InnerText" }
            };

            Assert.That(
                HmacEncoder.GenerateToken(first, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(second, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithANestedComplexProperty_WhenTheNestedValueChanges_ThenTheTokenChanges()
        {
            ObjectWithNestedComplexProperty first = new() { Name = "OuterName", Nested = new() { Text = "First" } };
            ObjectWithNestedComplexProperty second = new() { Name = "OuterName", Nested = new() { Text = "Second" } };

            Assert.That(
                HmacEncoder.GenerateToken(first, TestSharedSecret.Key),
                Is.Not.EqualTo(HmacEncoder.GenerateToken(second, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenTwoEqualButDistinctChildReferences_WhenGeneratingTheHmacToken_ThenTheTokensDiffer()
        {
            ObjectWithIgnoreAttributes sharedChild = new() { UsedProperty = "Value" };
            ObjectWithRepeatedChildReference shared = new()
            {
                First = sharedChild,
                Second = sharedChild,
                Collection = []
            };
            ObjectWithRepeatedChildReference distinct = new()
            {
                First = new() { UsedProperty = "Value" },
                Second = new() { UsedProperty = "Value" },
                Collection = []
            };

            Assert.That(
                HmacEncoder.GenerateToken(shared, TestSharedSecret.Key),
                Is.Not.EqualTo(HmacEncoder.GenerateToken(distinct, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenASelfReferencingObject_WhenGeneratingTheHmacToken_ThenTheRecursionTerminates()
        {
            SelfReferencingObject obj = new() { Value = "Value" };
            obj.Next = obj;

            string token = HmacEncoder.GenerateToken(obj, TestSharedSecret.Key);

            Assert.That(token, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void GivenTwoObjectsWithTheSameValuesDeclaredInDifferentOrder_WhenGeneratingTheHmacToken_ThenTheUnorderedPropertiesAreAlphabetical()
        {
            ObjectWithAlphabeticalProperties forward = new() { Alpha = "a", Beta = "b" };
            ObjectWithUnorderedPropertiesDeclaredInReverse reverse = new() { Alpha = "a", Beta = "b" };

            Assert.That(
                HmacEncoder.GenerateToken(forward, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(reverse, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenOrderedProperties_WhenGeneratingTheHmacToken_ThenTheTokenMatchesAlphabeticalOrdering()
        {
            ObjectWithOrderedPropertiesDeclaredInReverse ordered = new() { Alpha = "a", Beta = "b" };
            ObjectWithAlphabeticalProperties alphabetical = new() { Alpha = "a", Beta = "b" };

            Assert.That(
                HmacEncoder.GenerateToken(ordered, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(alphabetical, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenDuplicateOrderValues_WhenGeneratingTheHmacToken_ThenThePropertiesAreOrderedAlphabetically()
        {
            ObjectWithDuplicateOrderProperties duplicate = new() { Alpha = "a", Beta = "b" };
            ObjectWithExplicitOrderedAlphabeticalProperties sequential = new() { Alpha = "a", Beta = "b" };

            Assert.That(
                HmacEncoder.GenerateToken(duplicate, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(sequential, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenNegativeOrderValues_WhenGeneratingTheHmacToken_ThenTheOrderIsRespected()
        {
            ObjectWithNegativeOrderProperties first = new() { Alpha = "a", Beta = "b", Gamma = "c" };
            ObjectWithNegativeOrderProperties second = new() { Alpha = "b", Beta = "a", Gamma = "c" };

            Assert.That(
                HmacEncoder.GenerateToken(first, TestSharedSecret.Key),
                Is.Not.EqualTo(HmacEncoder.GenerateToken(second, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAnIgnoredOrderedProperty_WhenGeneratingTheHmacToken_ThenThePropertyIsExcluded()
        {
            ObjectWithIgnoredOrderedProperty ignored = new() { OrderedButIgnored = "Value", Value = "Kept" };
            ObjectWithNullableStringProperty kept = new() { Value = "Kept" };

            Assert.That(
                HmacEncoder.GenerateToken(ignored, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(kept, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenAnObjectWithAnOverriddenProperty_WhenGeneratingTheHmacToken_ThenTheDerivedValueIsSigned()
        {
            DerivedObjectWithOverriddenProperty derived = new() { Value = "Value" };
            ObjectWithNullableStringProperty plain = new() { Value = "Value" };

            Assert.That(
                HmacEncoder.GenerateToken(derived, TestSharedSecret.Key),
                Is.EqualTo(HmacEncoder.GenerateToken(plain, TestSharedSecret.Key)));
        }

        [Test]
        public void GivenADerivedObject_WhenGeneratingTheHmacToken_ThenTheInheritedAndDeclaredPropertiesAreSigned()
        {
            DerivedObjectWithPublicProperty first = new() { BaseValue = "BaseOne", DerivedValue = "DerivedOne" };
            DerivedObjectWithPublicProperty second = new() { BaseValue = "BaseTwo", DerivedValue = "DerivedOne" };
            DerivedObjectWithPublicProperty third = new() { BaseValue = "BaseOne", DerivedValue = "DerivedTwo" };

            string firstToken = HmacEncoder.GenerateToken(first, TestSharedSecret.Key);
            string secondToken = HmacEncoder.GenerateToken(second, TestSharedSecret.Key);
            string thirdToken = HmacEncoder.GenerateToken(third, TestSharedSecret.Key);

            Assert.That(firstToken, Is.Not.EqualTo(secondToken));
            Assert.That(firstToken, Is.Not.EqualTo(thirdToken));
        }

        [Test]
        public void GivenAnObjectWithAnIndexer_WhenGeneratingTheHmacToken_ThenATargetParameterCountExceptionIsThrown()
        {
            ObjectWithIndexerProperty obj = new();

            Assert.That(
                () => HmacEncoder.GenerateToken(obj, TestSharedSecret.Key),
                Throws.TypeOf<System.Reflection.TargetParameterCountException>());
        }

        [Test]
        [TestCase("SameValue", "SameValue", true)]
        [TestCase("OriginalValue", "ChangedValue", false)]
        public void GivenAnExpectedToken_WhenCheckingTheObsoleteIsTokenValid_ThenTheResultIsCorrect(
            string tokenValue,
            string candidateValue,
            bool isExpectedValid)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = tokenValue };
            string token = HmacEncoder.GenerateToken(obj, TestSharedSecret.Key);

            ObjectWithIgnoreAttributes candidate = new() { UsedProperty = candidateValue };

#pragma warning disable CS0618
            bool isValid = HmacEncoder.IsTokenValid(token, candidate, TestSharedSecret.Key);
#pragma warning restore CS0618

            Assert.That(isValid, Is.EqualTo(isExpectedValid));
        }
    }
}
