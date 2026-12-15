using System;
using System.Security;

using NuciSecurity.HMAC.UnitTests.Helpers;

using NUnit.Framework;

namespace NuciSecurity.HMAC.UnitTests
{
    public sealed class HmacValidatorTests
    {
        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenAValidToken_WhenValidating_ThenTheTokenIsValid(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };
            string token = HmacEncoder.GenerateToken(obj, sharedSecretKey);

            Assert.That(HmacValidator.IsTokenValid(token, obj, sharedSecretKey));
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenAValidToken_WhenValidating_ThenNoExceptionIsThrown(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };
            string token = HmacEncoder.GenerateToken(obj, sharedSecretKey);

            Assert.That(
                () => HmacValidator.Validate(token, obj, sharedSecretKey),
                Throws.Nothing);
        }

        [Test]
        [TestCase("invalid-token")]
        [TestCase("nWVxAwKhNBл0bbQBLHSatlFgoahLhFCl7A3SGCjJd7lzCLyguP8qY3LeB4dADxH3PLIudyC0O83kAbлm6w0jrqaa")]
        public void GivenAnInvalidToken_WhenValidating_ThenTheTokenIsNotValid(string invalidToken)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(HmacValidator.IsTokenValid(invalidToken, obj, TestSharedSecret.Key), Is.False);
        }

        [Test]
        [TestCase("invalid-token")]
        [TestCase("nWVxAwKhNBл0bbQBLHSatlFgoahLhFCl7A3SGCjJd7lzCLyguP8qY3LeB4dADxH3PLIudyC0O83kAbлm6w0jrqaa")]
        public void GivenAnInvalidToken_WhenValidating_ThenASecurityExceptionIsThrown(string invalidToken)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(
                () => HmacValidator.Validate(invalidToken, obj, TestSharedSecret.Key),
                Throws.TypeOf<SecurityException>());
        }

        [Test]
        public void GivenAnInvalidToken_WhenValidating_ThenTheExceptionMessageIsTheDocumentedMessage()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            SecurityException exception = Assert.Throws<SecurityException>(
                () => HmacValidator.Validate("invalid-token", obj, TestSharedSecret.Key))!;

            Assert.That(exception.Message, Is.EqualTo("The HMAC token is not valid."));
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenAnEmptyToken_WhenValidating_ThenTheTokenIsNotValid(string? expectedToken)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(
                HmacValidator.IsTokenValid(expectedToken!, obj, TestSharedSecret.Key),
                Is.False);
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenAnEmptyToken_WhenValidating_ThenTheEmptyTokenIsRejectedBeforeInputValidation(string? expectedToken)
        {
            ObjectWithIgnoreAttributes? obj = null;

            Assert.That(
                HmacValidator.IsTokenValid(expectedToken!, obj!, null!),
                Is.False);
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenAnEmptyToken_WhenValidating_ThenASecurityExceptionIsThrown(string? expectedToken)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(
                () => HmacValidator.Validate(expectedToken!, obj, TestSharedSecret.Key),
                Throws.TypeOf<SecurityException>());
        }

        [Test]
        public void GivenANullObject_WhenValidating_ThenAnArgumentNullExceptionIsThrown()
        {
            ObjectWithIgnoreAttributes? obj = null;

            Assert.That(
                () => HmacValidator.IsTokenValid("token", obj!, TestSharedSecret.Key),
                Throws.ArgumentNullException);
        }

        [Test]
        public void GivenANullObject_WhenValidating_ThenTheExceptionNamesTheObject()
        {
            ObjectWithIgnoreAttributes? obj = null;

            ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
                () => HmacValidator.IsTokenValid("token", obj!, TestSharedSecret.Key))!;

            Assert.That(exception.ParamName, Is.EqualTo("obj"));
        }

        [Test]
        public void GivenANullSecret_WhenValidating_ThenAnArgumentNullExceptionIsThrown()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(
                () => HmacValidator.IsTokenValid("token", obj, null!),
                Throws.ArgumentNullException);
        }

        [Test]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenABlankSecret_WhenValidating_ThenAnArgumentExceptionIsThrown(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            Assert.That(
                () => HmacValidator.IsTokenValid("token", obj, sharedSecretKey),
                Throws.InstanceOf<ArgumentException>());
        }

        [Test]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void GivenAnInvalidSecret_WhenValidating_ThenTheExceptionNamesTheSecret(string? sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };

            ArgumentException exception = Assert.Catch<ArgumentException>(
                () => HmacValidator.IsTokenValid("token", obj, sharedSecretKey!))!;

            Assert.That(exception.ParamName, Is.EqualTo("sharedSecretKey"));
        }

        [Test]
        public void GivenANullObject_WhenCallingValidate_ThenAnArgumentNullExceptionIsThrown()
        {
            ObjectWithIgnoreAttributes? obj = null;

            Assert.That(
                () => HmacValidator.Validate("token", obj!, TestSharedSecret.Key),
                Throws.ArgumentNullException);
        }

        [Test]
        public void GivenATamperedObject_WhenValidating_ThenTheTokenIsNotValid()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "OriginalValue" };
            string token = HmacEncoder.GenerateToken(obj, TestSharedSecret.Key);

            obj.UsedProperty = "TamperedValue";

            Assert.That(HmacValidator.IsTokenValid(token, obj, TestSharedSecret.Key), Is.False);
        }

        [Test]
        public void GivenADifferentSecret_WhenValidating_ThenTheTokenIsNotValid()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };
            string token = HmacEncoder.GenerateToken(obj, "TestPassword!");

            Assert.That(HmacValidator.IsTokenValid(token, obj, "NucileRullz!"), Is.False);
        }

        [Test]
        public void GivenAnIgnoredPropertyChanged_WhenValidating_ThenTheTokenRemainsValid()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value", IgnoredProperty = "FirstIgnored" };
            string token = HmacEncoder.GenerateToken(obj, TestSharedSecret.Key);

            obj.IgnoredProperty = "SecondIgnored";

            Assert.That(HmacValidator.IsTokenValid(token, obj, TestSharedSecret.Key));
        }

        [Test]
        [TestCase("Value", true)]
        [TestCase("DifferentValue", false)]
        public void GivenAToken_WhenValidatingWithBothMethods_ThenBothMethodsAgree(string usedPropertyValue, bool isExpectedValid)
        {
            ObjectWithIgnoreAttributes reference = new() { UsedProperty = "Value" };
            string token = HmacEncoder.GenerateToken(reference, TestSharedSecret.Key);

            ObjectWithIgnoreAttributes candidate = new() { UsedProperty = usedPropertyValue };

            bool isValid = HmacValidator.IsTokenValid(token, candidate, TestSharedSecret.Key);

            Assert.That(isValid, Is.EqualTo(isExpectedValid));

            if (isExpectedValid)
            {
                Assert.That(() => HmacValidator.Validate(token, candidate, TestSharedSecret.Key), Throws.Nothing);

                return;
            }

            Assert.That(
                () => HmacValidator.Validate(token, candidate, TestSharedSecret.Key),
                Throws.TypeOf<SecurityException>());
        }

        [Test]
        public void GivenATokenWithDifferentCasing_WhenValidating_ThenTheTokenIsNotValid()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };
            string token = HmacEncoder.GenerateToken(obj, TestSharedSecret.Key);

            Assert.That(
                HmacValidator.IsTokenValid(token.ToUpperInvariant(), obj, TestSharedSecret.Key),
                Is.False);
        }

        [Test]
        public void GivenATokenWithTrailingWhitespace_WhenValidating_ThenTheTokenIsNotValid()
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };
            string token = HmacEncoder.GenerateToken(obj, TestSharedSecret.Key);

            Assert.That(
                HmacValidator.IsTokenValid(token + " ", obj, TestSharedSecret.Key),
                Is.False);
        }

        [Test]
        [TestCase("TestPassword!")]
        [TestCase("NucileRullz!")]
        public void GivenTheSameObject_WhenValidatingRepeatedly_ThenTheResultIsStable(string sharedSecretKey)
        {
            ObjectWithIgnoreAttributes obj = new() { UsedProperty = "Value" };
            string token = HmacEncoder.GenerateToken(obj, sharedSecretKey);

            bool firstResult = HmacValidator.IsTokenValid(token, obj, sharedSecretKey);
            bool secondResult = HmacValidator.IsTokenValid(token, obj, sharedSecretKey);

            Assert.That(firstResult, Is.EqualTo(secondResult));
        }
    }
}
