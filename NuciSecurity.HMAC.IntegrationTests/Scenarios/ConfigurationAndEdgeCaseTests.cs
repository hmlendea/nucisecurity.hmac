using System;
using System.Collections.Generic;
using System.Text.Json;

using NuciSecurity.HMAC;

using NUnit.Framework;

namespace NuciSecurity.HMAC.IntegrationTests.Scenarios
{
    /// <summary>
    /// Integration tests for configuration scenarios and edge cases.
    /// </summary>
    [TestFixture]
    public sealed class ConfigurationAndEdgeCaseTests
    {
        private const string TestSecret = "TestSecret-2026-ConfigurationKey!";

        /// <summary>
        /// Configuration object with various property types.
        /// </summary>
        public sealed class AppConfiguration
        {
            public string ApplicationName { get; set; } = string.Empty;
            public string Version { get; set; } = string.Empty;
            public bool DebugMode { get; set; }
            public int MaxConnections { get; set; }
            public long CacheExpirationMs { get; set; }
            public double Threshold { get; set; }
            public decimal Price { get; set; }
            public DateTime ReleaseDate { get; set; }
            public TimeSpan Timeout { get; set; }
            public Guid InstanceId { get; set; }
            public Uri BaseUrl { get; set; } = new("http://localhost");
            public List<string> AllowedHosts { get; set; } = new();
            public Dictionary<string, string> ConnectionStrings { get; set; } = new();
            public Dictionary<string, int> Ports { get; set; } = new();
            public NestedConfig Database { get; set; } = new();
        }

        /// <summary>
        /// Nested configuration object.
        /// </summary>
        public sealed class NestedConfig
        {
            public string Host { get; set; } = string.Empty;
            public int Port { get; set; }
            public string Name { get; set; } = string.Empty;
            public bool UseSsl { get; set; }
            public List<string> Replicas { get; set; } = new();
        }

        /// <summary>
        /// Object with ignored properties for testing HmacIgnoreAttribute.
        /// </summary>
        public sealed class ConfigWithIgnoredProperties
        {
            public string IncludedProperty { get; set; } = string.Empty;

            [HmacIgnore]
            public string IgnoredProperty { get; set; } = string.Empty;

            [HmacIgnore]
            public string AnotherIgnoredProperty { get; set; } = string.Empty;

            public int IncludedNumber { get; set; }
        }

        /// <summary>
        /// Object with ordered properties for testing HmacOrderAttribute.
        /// </summary>
        public sealed class ConfigWithOrderedProperties
        {
            [HmacOrder(3)]
            public string Third { get; set; } = string.Empty;

            [HmacOrder(1)]
            public string First { get; set; } = string.Empty;

            [HmacOrder(2)]
            public string Second { get; set; } = string.Empty;

            public string NoOrder { get; set; } = string.Empty;
        }

        [Test]
        public void GivenComplexConfigurationObject_WhenGeneratingToken_ThenTokenIsDeterministic()
        {
            // Arrange
            var config = new AppConfiguration
            {
                ApplicationName = "NuciSecurity.HMAC.TestApp",
                Version = "4.1.5",
                DebugMode = true,
                MaxConnections = 100,
                CacheExpirationMs = 3600000,
                Threshold = 0.95,
                Price = 99.99m,
                ReleaseDate = new DateTime(2026, 1, 15, 10, 30, 0, DateTimeKind.Utc),
                Timeout = TimeSpan.FromSeconds(30),
                InstanceId = Guid.Parse("12345678-1234-1234-1234-123456789012"),
                BaseUrl = new Uri("https://api.example.com"),
                AllowedHosts = new List<string> { "localhost", "api.example.com", "cdn.example.com" },
                ConnectionStrings = new Dictionary<string, string>
                {
                    { "Default", "Server=localhost;Database=Test;Trusted_Connection=True;" },
                    { "ReadOnly", "Server=readonly;Database=Test;Trusted_Connection=True;" }
                },
                Ports = new Dictionary<string, int>
                {
                    { "http", 80 },
                    { "https", 443 },
                    { "grpc", 5000 }
                },
                Database = new NestedConfig
                {
                    Host = "db.example.com",
                    Port = 5432,
                    Name = "NuciSecurityDB",
                    UseSsl = true,
                    Replicas = new List<string> { "db-replica-1", "db-replica-2" }
                }
            };

            // Act - Generate token multiple times
            string token1 = HmacEncoder.GenerateToken(config, TestSecret);
            string token2 = HmacEncoder.GenerateToken(config, TestSecret);
            string token3 = HmacEncoder.GenerateToken(config, TestSecret);

            // Assert - All tokens should be identical (deterministic)
            Assert.That(token1, Is.EqualTo(token2));
            Assert.That(token2, Is.EqualTo(token3));
            Assert.That(token1, Is.Not.Null.And.Not.Empty);

            // Validate each token
            Assert.That(HmacValidator.IsTokenValid(token1, config, TestSecret), Is.True);
            Assert.That(HmacValidator.IsTokenValid(token2, config, TestSecret), Is.True);
            Assert.That(HmacValidator.IsTokenValid(token3, config, TestSecret), Is.True);
        }

        [Test]
        public void GivenConfigurationWithIgnoredProperties_WhenGeneratingToken_ThenIgnoredPropertiesExcluded()
        {
            // Arrange
            var config1 = new ConfigWithIgnoredProperties
            {
                IncludedProperty = "value1",
                IgnoredProperty = "secret1",
                AnotherIgnoredProperty = "secret2",
                IncludedNumber = 42
            };

            var config2 = new ConfigWithIgnoredProperties
            {
                IncludedProperty = "value1",
                IgnoredProperty = "different-secret", // Different ignored value
                AnotherIgnoredProperty = "also-different",
                IncludedNumber = 42
            };

            // Act
            string token1 = HmacEncoder.GenerateToken(config1, TestSecret);
            string token2 = HmacEncoder.GenerateToken(config2, TestSecret);

            // Assert - Tokens should be equal because ignored properties are excluded
            Assert.That(token1, Is.EqualTo(token2), "Ignored properties should not affect token generation");
            Assert.That(HmacValidator.IsTokenValid(token1, config1, TestSecret), Is.True);
            Assert.That(HmacValidator.IsTokenValid(token1, config2, TestSecret), Is.True);
        }

        [Test]
        public void GivenConfigurationWithOrderedProperties_WhenGeneratingToken_ThenOrderRespected()
        {
            // Arrange
            var config1 = new ConfigWithOrderedProperties
            {
                First = "A",
                Second = "B",
                Third = "C",
                NoOrder = "D"
            };

            var config2 = new ConfigWithOrderedProperties
            {
                First = "A",
                Second = "B",
                Third = "C",
                NoOrder = "D"
            };

            // Act
            string token1 = HmacEncoder.GenerateToken(config1, TestSecret);
            string token2 = HmacEncoder.GenerateToken(config2, TestSecret);

            // Assert - Same values in same order should produce same token
            Assert.That(token1, Is.EqualTo(token2));

            // Verify order matters by creating different order
            var config3 = new ConfigWithOrderedProperties
            {
                First = "A",
                Second = "B",
                Third = "C",
                NoOrder = "D"
            };

            // The order should be: First (1), Second (2), Third (3), NoOrder (MaxValue)
            // So changing NoOrder should change the token
            var config4 = new ConfigWithOrderedProperties
            {
                First = "A",
                Second = "B",
                Third = "C",
                NoOrder = "DIFFERENT"
            };

            string token3 = HmacEncoder.GenerateToken(config3, TestSecret);
            string token4 = HmacEncoder.GenerateToken(config4, TestSecret);

            Assert.That(token3, Is.Not.EqualTo(token4), "Properties without explicit order should still affect token");
        }

        [Test]
        public void GivenNullValuesInConfiguration_WhenGeneratingToken_ThenHandledGracefully()
        {
            // Arrange
            var config = new AppConfiguration
            {
                ApplicationName = "TestApp",
                Version = "1.0.0",
                DebugMode = false,
                MaxConnections = 10,
                AllowedHosts = null!, // Null collection
                ConnectionStrings = null!, // Null dictionary
                Database = null! // Null nested object
            };

            // Act & Assert - Should not throw
            Assert.DoesNotThrow(() =>
            {
                string token = HmacEncoder.GenerateToken(config, TestSecret);
                Assert.That(token, Is.Not.Null.And.Not.Empty);
                Assert.That(HmacValidator.IsTokenValid(token, config, TestSecret), Is.True);
            });
        }

        [Test]
        public void GivenEmptyCollectionsInConfiguration_WhenGeneratingToken_ThenHandledGracefully()
        {
            // Arrange
            var config = new AppConfiguration
            {
                ApplicationName = "TestApp",
                Version = "1.0.0",
                AllowedHosts = new List<string>(), // Empty list
                ConnectionStrings = new Dictionary<string, string>(), // Empty dictionary
                Ports = new Dictionary<string, int>(), // Empty dictionary
                Database = new NestedConfig
                {
                    Replicas = new List<string>() // Empty list
                }
            };

            // Act
            string token = HmacEncoder.GenerateToken(config, TestSecret);

            // Assert
            Assert.That(token, Is.Not.Null.And.Not.Empty);
            Assert.That(HmacValidator.IsTokenValid(token, config, TestSecret), Is.True);
        }

        [Test]
        public void GivenConfigurationSerializedAndDeserialized_WhenValidatingToken_ThenValidationSucceeds()
        {
            // Arrange
            var originalConfig = new AppConfiguration
            {
                ApplicationName = "SerializationTest",
                Version = "2.0.0",
                DebugMode = true,
                MaxConnections = 50,
                AllowedHosts = new List<string> { "host1", "host2" },
                ConnectionStrings = new Dictionary<string, string> { { "main", "conn-string" } },
                Database = new NestedConfig
                {
                    Host = "localhost",
                    Port = 5432,
                    Name = "TestDB",
                    UseSsl = false,
                    Replicas = new List<string> { "replica1" }
                }
            };

            string token = HmacEncoder.GenerateToken(originalConfig, TestSecret);

            // Act - Serialize and deserialize (simulating config persistence/transport)
            string json = JsonSerializer.Serialize(originalConfig);
            var deserializedConfig = JsonSerializer.Deserialize<AppConfiguration>(json)!;

            // Assert
            bool isValid = HmacValidator.IsTokenValid(token, deserializedConfig, TestSecret);
            Assert.That(isValid, Is.True, "Deserialized configuration should validate against original token");
        }

        [Test]
        public void GivenVeryLongStringProperties_WhenGeneratingToken_ThenTokenGeneratedSuccessfully()
        {
            // Arrange
            var config = new AppConfiguration
            {
                ApplicationName = new string('A', 10000), // 10KB string
                Version = new string('B', 5000), // 5KB string
                AllowedHosts = new List<string> { new string('C', 1000), new string('D', 1000) }
            };

            // Act
            string token = HmacEncoder.GenerateToken(config, TestSecret);

            // Assert
            Assert.That(token, Is.Not.Null.And.Not.Empty);
            Assert.That(HmacValidator.IsTokenValid(token, config, TestSecret), Is.True);
        }

        [Test]
        public void GivenUnicodeAndSpecialCharacters_WhenGeneratingToken_ThenTokenGeneratedSuccessfully()
        {
            // Arrange
            var config = new AppConfiguration
            {
                ApplicationName = "Тест Приложение 🚀 测试应用程序",
                Version = "1.0.0-α+β.γ",
                AllowedHosts = new List<string> { "café.example.com", "naïve.example.com", "résumé.example.com" },
                ConnectionStrings = new Dictionary<string, string>
                {
                    { "unicode", "Server=сервер;Database=база_данных;User=пользователь;Password=пароль;" }
                }
            };

            // Act
            string token = HmacEncoder.GenerateToken(config, TestSecret);

            // Assert
            Assert.That(token, Is.Not.Null.And.Not.Empty);
            Assert.That(HmacValidator.IsTokenValid(token, config, TestSecret), Is.True);
        }
    }
}