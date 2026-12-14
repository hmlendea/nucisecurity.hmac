using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using NuciSecurity.HMAC;

using NUnit.Framework;

namespace NuciSecurity.HMAC.IntegrationTests.Scenarios
{
    /// <summary>
    /// Integration tests simulating API authentication scenarios using HMAC tokens.
    /// </summary>
    [TestFixture]
    public sealed class ApiAuthenticationScenarioTests
    {
        private const string SharedSecretKey = "ApiSharedSecretKey-2026-SecureKey!";

        /// <summary>
        /// Represents a request payload for API authentication.
        /// </summary>
        public sealed class ApiRequest
        {
            public string UserId { get; set; } = string.Empty;
            public string Action { get; set; } = string.Empty;
            public long Timestamp { get; set; }
            public string Nonce { get; set; } = string.Empty;
            public Dictionary<string, string> Metadata { get; set; } = new();
        }

        /// <summary>
        /// Represents an API response.
        /// </summary>
        public sealed class ApiResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = string.Empty;
            public string Token { get; set; } = string.Empty;
        }

        [Test]
        public async Task GivenValidRequest_WhenGeneratingAndValidatingToken_ThenAuthenticationSucceeds()
        {
            // Arrange
            var request = new ApiRequest
            {
                UserId = "user-12345",
                Action = "GetUserProfile",
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Nonce = Guid.NewGuid().ToString("N"),
                Metadata = new Dictionary<string, string>
                {
                    { "ip", "192.168.1.100" },
                    { "user-agent", "TestClient/1.0" }
                }
            };

            // Act - Generate token (client side)
            string token = HmacEncoder.GenerateToken(request, SharedSecretKey);

            // Simulate sending request with token
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.example.com/authenticate");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("HMAC", token);
            httpRequest.Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            // Act - Validate token (server side)
            bool isValid = HmacValidator.IsTokenValid(token, request, SharedSecretKey);

            // Assert
            Assert.That(isValid, Is.True, "Valid token should pass validation");
        }

        [Test]
        public async Task GivenTamperedRequest_WhenValidatingToken_ThenAuthenticationFails()
        {
            // Arrange
            var originalRequest = new ApiRequest
            {
                UserId = "user-12345",
                Action = "GetUserProfile",
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Nonce = Guid.NewGuid().ToString("N")
            };

            string token = HmacEncoder.GenerateToken(originalRequest, SharedSecretKey);

            // Act - Tamper with the request after token generation
            var tamperedRequest = new ApiRequest
            {
                UserId = "user-99999", // Changed user ID
                Action = "GetUserProfile",
                Timestamp = originalRequest.Timestamp,
                Nonce = originalRequest.Nonce
            };

            bool isValid = HmacValidator.IsTokenValid(token, tamperedRequest, SharedSecretKey);

            // Assert
            Assert.That(isValid, Is.False, "Tampered request should fail validation");
        }

        [Test]
        public async Task GivenReplayedRequest_WhenValidatingToken_ThenAuthenticationSucceeds()
        {
            // Arrange
            var request = new ApiRequest
            {
                UserId = "user-12345",
                Action = "GetUserProfile",
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Nonce = Guid.NewGuid().ToString("N")
            };

            string token = HmacEncoder.GenerateToken(request, SharedSecretKey);

            // Act - Replay the exact same request (simulating legitimate retry)
            bool isValid1 = HmacValidator.IsTokenValid(token, request, SharedSecretKey);
            bool isValid2 = HmacValidator.IsTokenValid(token, request, SharedSecretKey);
            bool isValid3 = HmacValidator.IsTokenValid(token, request, SharedSecretKey);

            // Assert
            Assert.That(isValid1, Is.True);
            Assert.That(isValid2, Is.True);
            Assert.That(isValid3, Is.True);
        }

        [Test]
        public async Task GivenDifferentSecretKey_WhenValidatingToken_ThenAuthenticationFails()
        {
            // Arrange
            var request = new ApiRequest
            {
                UserId = "user-12345",
                Action = "GetUserProfile",
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Nonce = Guid.NewGuid().ToString("N")
            };

            string token = HmacEncoder.GenerateToken(request, SharedSecretKey);
            string wrongSecretKey = "WrongSecretKey-2026-InvalidKey!";

            // Act
            bool isValid = HmacValidator.IsTokenValid(token, request, wrongSecretKey);

            // Assert
            Assert.That(isValid, Is.False, "Token generated with different secret should fail validation");
        }

        [Test]
        public async Task GivenEmptyRequest_WhenGeneratingToken_ThenTokenIsGenerated()
        {
            // Arrange
            var request = new ApiRequest();

            // Act
            string token = HmacEncoder.GenerateToken(request, SharedSecretKey);
            bool isValid = HmacValidator.IsTokenValid(token, request, SharedSecretKey);

            // Assert
            Assert.That(token, Is.Not.Null.And.Not.Empty);
            Assert.That(isValid, Is.True);
        }

        [Test]
        public async Task GivenRequestWithComplexMetadata_WhenGeneratingAndValidatingToken_ThenAuthenticationSucceeds()
        {
            // Arrange
            var request = new ApiRequest
            {
                UserId = "user-12345",
                Action = "UpdateUserProfile",
                Timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                Nonce = Guid.NewGuid().ToString("N"),
                Metadata = new Dictionary<string, string>
                {
                    { "ip", "192.168.1.100" },
                    { "user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)" },
                    { "session-id", "sess-abc123" },
                    { "request-id", Guid.NewGuid().ToString() },
                    { "correlation-id", Guid.NewGuid().ToString() }
                }
            };

            // Act
            string token = HmacEncoder.GenerateToken(request, SharedSecretKey);
            bool isValid = HmacValidator.IsTokenValid(token, request, SharedSecretKey);

            // Assert
            Assert.That(isValid, Is.True);
        }
    }
}