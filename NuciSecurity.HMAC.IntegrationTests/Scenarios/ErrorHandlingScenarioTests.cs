using System;
using System.Collections.Generic;
using System.Security;

using NuciSecurity.HMAC;

using NUnit.Framework;

namespace NuciSecurity.HMAC.IntegrationTests.Scenarios
{
    /// <summary>
    /// Integration tests for error handling scenarios.
    /// </summary>
    [TestFixture]
    public sealed class ErrorHandlingScenarioTests
    {
        private const string TestSecret = "ErrorHandlingSecret-2026-TestKey!";

        /// <summary>
        /// Test object for error handling scenarios.
        /// </summary>
        public sealed class ErrorTestObject
        {
            public string Property1 { get; set; } = string.Empty;
            public int Property2 { get; set; }
            public DateTime Property3 { get; set; }
        }

        [Test]
        public void GivenNullObject_WhenGeneratingToken_ThenThrowsArgumentNullException()
        {
            // Arrange
            ErrorTestObject nullObject = null!;

            // Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() =>
                HmacEncoder.GenerateToken(nullObject, TestSecret));

            Assert.That(exception.ParamName, Is.EqualTo("obj"));
        }

        [Test]
        public void GivenNullSecretKey_WhenGeneratingToken_ThenThrowsArgumentNullException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };

            // Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() =>
                HmacEncoder.GenerateToken(obj, null!));

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenEmptySecretKey_WhenGeneratingToken_ThenThrowsArgumentException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                HmacEncoder.GenerateToken(obj, string.Empty));

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenWhitespaceSecretKey_WhenGeneratingToken_ThenThrowsArgumentException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                HmacEncoder.GenerateToken(obj, "   "));

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenNullToken_WhenValidating_ThenReturnsFalse()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };

            // Act
            bool isValid = HmacValidator.IsTokenValid(null!, obj, TestSecret);

            // Assert
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void GivenEmptyToken_WhenValidating_ThenReturnsFalse()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };

            // Act
            bool isValid = HmacValidator.IsTokenValid(string.Empty, obj, TestSecret);

            // Assert
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void GivenWhitespaceToken_WhenValidating_ThenReturnsFalse()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };

            // Act
            bool isValid = HmacValidator.IsTokenValid("   ", obj, TestSecret);

            // Assert
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void GivenNullObject_WhenValidating_ThenThrowsArgumentNullException()
        {
            // Arrange
            string token = "some-token";
            ErrorTestObject nullObject = null!;

            // Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() =>
                HmacValidator.IsTokenValid(token, nullObject, TestSecret));

            Assert.That(exception.ParamName, Is.EqualTo("obj"));
        }

        [Test]
        public void GivenNullSecretKey_WhenValidating_ThenThrowsArgumentNullException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };
            string token = "some-token";

            // Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() =>
                HmacValidator.IsTokenValid(token, obj, null!));

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenEmptySecretKey_WhenValidating_ThenThrowsArgumentException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };
            string token = "some-token";

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() =>
                HmacValidator.IsTokenValid(token, obj, string.Empty));

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenInvalidTokenFormat_WhenValidating_ThenReturnsFalse()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };
            string invalidToken = "this-is-not-a-valid-base64-token!!!";

            // Act
            bool isValid = HmacValidator.IsTokenValid(invalidToken, obj, TestSecret);

            // Assert
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void GivenValidTokenButWrongObject_WhenValidating_ThenReturnsFalse()
        {
            // Arrange
            var originalObject = new ErrorTestObject { Property1 = "original", Property2 = 100 };
            var differentObject = new ErrorTestObject { Property1 = "different", Property2 = 200 };

            string token = HmacEncoder.GenerateToken(originalObject, TestSecret);

            // Act
            bool isValid = HmacValidator.IsTokenValid(token, differentObject, TestSecret);

            // Assert
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void GivenValidTokenButWrongSecret_WhenValidating_ThenReturnsFalse()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };
            string token = HmacEncoder.GenerateToken(obj, TestSecret);
            string wrongSecret = "WrongSecret-2026-Invalid!";

            // Act
            bool isValid = HmacValidator.IsTokenValid(token, obj, wrongSecret);

            // Assert
            Assert.That(isValid, Is.False);
        }

        [Test]
        public void GivenValidateMethodWithInvalidToken_ThenThrowsSecurityException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };
            string invalidToken = "invalid-token";

            // Act & Assert
            var exception = Assert.Throws<SecurityException>(() =>
                HmacValidator.Validate(invalidToken, obj, TestSecret));

            Assert.That(exception.Message, Is.EqualTo("The HMAC token is not valid."));
        }

        [Test]
        public void GivenValidateMethodWithValidToken_ThenDoesNotThrow()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };
            string token = HmacEncoder.GenerateToken(obj, TestSecret);

            // Act & Assert
            Assert.DoesNotThrow(() =>
                HmacValidator.Validate(token, obj, TestSecret));
        }

        [Test]
        public void GivenValidateMethodWithNullToken_ThenThrowsSecurityException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };

            // Act & Assert
            var exception = Assert.Throws<SecurityException>(() =>
                HmacValidator.Validate(null!, obj, TestSecret));

            Assert.That(exception.Message, Is.EqualTo("The HMAC token is not valid."));
        }

        [Test]
        public void GivenValidateMethodWithNullObject_ThenThrowsArgumentNullException()
        {
            // Arrange
            string token = "some-token";
            ErrorTestObject nullObject = null!;

            // Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() =>
                HmacValidator.Validate(token, nullObject, TestSecret));

            Assert.That(exception.ParamName, Is.EqualTo("obj"));
        }

        [Test]
        public void GivenValidateMethodWithNullSecret_ThenThrowsArgumentNullException()
        {
            // Arrange
            var obj = new ErrorTestObject { Property1 = "test", Property2 = 42 };
            string token = "some-token";

            // Act & Assert
            var exception = Assert.Throws<ArgumentNullException>(() =>
                HmacValidator.Validate(token, obj, null!));

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenObjectWithCircularReference_WhenGeneratingToken_ThenHandlesGracefully()
        {
            // Arrange - Create object with circular reference
            var obj1 = new CircularReferenceObject { Name = "Object1" };
            var obj2 = new CircularReferenceObject { Name = "Object2" };
            obj1.Reference = obj2;
            obj2.Reference = obj1;

            // Act & Assert - Should not throw StackOverflowException
            Assert.DoesNotThrow(() =>
            {
                string token = HmacEncoder.GenerateToken(obj1, TestSecret);
                Assert.That(token, Is.Not.Null.And.Not.Empty);
            });
        }

        /// <summary>
        /// Object with circular reference for testing.
        /// </summary>
        public sealed class CircularReferenceObject
        {
            public string Name { get; set; } = string.Empty;
            public CircularReferenceObject Reference { get; set; } = null!;
        }

        [Test]
        public void GivenObjectWithDeepNesting_WhenGeneratingToken_ThenHandlesGracefully()
        {
            // Arrange - Create deeply nested object
            var deepObject = CreateDeeplyNestedObject(100);

            // Act & Assert - Should not throw StackOverflowException
            Assert.DoesNotThrow(() =>
            {
                string token = HmacEncoder.GenerateToken(deepObject, TestSecret);
                Assert.That(token, Is.Not.Null.And.Not.Empty);
            });
        }

        private static DeepNestingObject CreateDeeplyNestedObject(int depth)
        {
            var root = new DeepNestingObject { Level = 0, Value = "Root" };
            var current = root;

            for (int i = 1; i < depth; i++)
            {
                current.Nested = new DeepNestingObject { Level = i, Value = $"Level {i}" };
                current = current.Nested;
            }

            return root;
        }

        /// <summary>
        /// Deeply nested object for testing.
        /// </summary>
        public sealed class DeepNestingObject
        {
            public int Level { get; set; }
            public string Value { get; set; } = string.Empty;
            public DeepNestingObject Nested { get; set; } = null!;
        }

        [Test]
        public void GivenObjectWithManyProperties_WhenGeneratingToken_ThenHandlesGracefully()
        {
            // Arrange - Object with many properties
            var obj = new ManyPropertiesObject
            {
                Prop01 = "Value01", Prop02 = "Value02", Prop03 = "Value03", Prop04 = "Value04", Prop05 = "Value05",
                Prop06 = "Value06", Prop07 = "Value07", Prop08 = "Value08", Prop09 = "Value09", Prop10 = "Value10",
                Prop11 = "Value11", Prop12 = "Value12", Prop13 = "Value13", Prop14 = "Value14", Prop15 = "Value15",
                Prop16 = "Value16", Prop17 = "Value17", Prop18 = "Value18", Prop19 = "Value19", Prop20 = "Value20",
                Prop21 = "Value21", Prop22 = "Value22", Prop23 = "Value23", Prop24 = "Value24", Prop25 = "Value25",
                Prop26 = "Value26", Prop27 = "Value27", Prop28 = "Value28", Prop29 = "Value29", Prop30 = "Value30",
                Prop31 = "Value31", Prop32 = "Value32", Prop33 = "Value33", Prop34 = "Value34", Prop35 = "Value35",
                Prop36 = "Value36", Prop37 = "Value37", Prop38 = "Value38", Prop39 = "Value39", Prop40 = "Value40",
                Prop41 = "Value41", Prop42 = "Value42", Prop43 = "Value43", Prop44 = "Value44", Prop45 = "Value45",
                Prop46 = "Value46", Prop47 = "Value47", Prop48 = "Value48", Prop49 = "Value49", Prop50 = "Value50"
            };

            // Act
            string token = HmacEncoder.GenerateToken(obj, TestSecret);

            // Assert
            Assert.That(token, Is.Not.Null.And.Not.Empty);
            Assert.That(HmacValidator.IsTokenValid(token, obj, TestSecret), Is.True);
        }

        /// <summary>
        /// Object with many properties for testing.
        /// </summary>
        public sealed class ManyPropertiesObject
        {
            public string Prop01 { get; set; } = string.Empty;
            public string Prop02 { get; set; } = string.Empty;
            public string Prop03 { get; set; } = string.Empty;
            public string Prop04 { get; set; } = string.Empty;
            public string Prop05 { get; set; } = string.Empty;
            public string Prop06 { get; set; } = string.Empty;
            public string Prop07 { get; set; } = string.Empty;
            public string Prop08 { get; set; } = string.Empty;
            public string Prop09 { get; set; } = string.Empty;
            public string Prop10 { get; set; } = string.Empty;
            public string Prop11 { get; set; } = string.Empty;
            public string Prop12 { get; set; } = string.Empty;
            public string Prop13 { get; set; } = string.Empty;
            public string Prop14 { get; set; } = string.Empty;
            public string Prop15 { get; set; } = string.Empty;
            public string Prop16 { get; set; } = string.Empty;
            public string Prop17 { get; set; } = string.Empty;
            public string Prop18 { get; set; } = string.Empty;
            public string Prop19 { get; set; } = string.Empty;
            public string Prop20 { get; set; } = string.Empty;
            public string Prop21 { get; set; } = string.Empty;
            public string Prop22 { get; set; } = string.Empty;
            public string Prop23 { get; set; } = string.Empty;
            public string Prop24 { get; set; } = string.Empty;
            public string Prop25 { get; set; } = string.Empty;
            public string Prop26 { get; set; } = string.Empty;
            public string Prop27 { get; set; } = string.Empty;
            public string Prop28 { get; set; } = string.Empty;
            public string Prop29 { get; set; } = string.Empty;
            public string Prop30 { get; set; } = string.Empty;
            public string Prop31 { get; set; } = string.Empty;
            public string Prop32 { get; set; } = string.Empty;
            public string Prop33 { get; set; } = string.Empty;
            public string Prop34 { get; set; } = string.Empty;
            public string Prop35 { get; set; } = string.Empty;
            public string Prop36 { get; set; } = string.Empty;
            public string Prop37 { get; set; } = string.Empty;
            public string Prop38 { get; set; } = string.Empty;
            public string Prop39 { get; set; } = string.Empty;
            public string Prop40 { get; set; } = string.Empty;
            public string Prop41 { get; set; } = string.Empty;
            public string Prop42 { get; set; } = string.Empty;
            public string Prop43 { get; set; } = string.Empty;
            public string Prop44 { get; set; } = string.Empty;
            public string Prop45 { get; set; } = string.Empty;
            public string Prop46 { get; set; } = string.Empty;
            public string Prop47 { get; set; } = string.Empty;
            public string Prop48 { get; set; } = string.Empty;
            public string Prop49 { get; set; } = string.Empty;
            public string Prop50 { get; set; } = string.Empty;
        }
    }
}