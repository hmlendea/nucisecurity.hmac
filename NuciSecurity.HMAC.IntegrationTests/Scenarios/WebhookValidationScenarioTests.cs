using System;
using System.Collections.Generic;
using System.Text.Json;

using NuciSecurity.HMAC;

using NUnit.Framework;

namespace NuciSecurity.HMAC.IntegrationTests.Scenarios
{
    /// <summary>
    /// Integration tests simulating webhook validation scenarios using HMAC tokens.
    /// </summary>
    [TestFixture]
    public sealed class WebhookValidationScenarioTests
    {
        private const string WebhookSecret = "WebhookSecret-2026-SigningKey!";

        /// <summary>
        /// Represents a webhook payload from a payment provider (without signature).
        /// </summary>
        public sealed class PaymentWebhookPayload
        {
            public string EventId { get; set; } = string.Empty;
            public string EventType { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public PaymentData Data { get; set; } = new();
        }

        /// <summary>
        /// Payment data within the webhook.
        /// </summary>
        public sealed class PaymentData
        {
            public string PaymentId { get; set; } = string.Empty;
            public string CustomerId { get; set; } = string.Empty;
            public decimal Amount { get; set; }
            public string Currency { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public Dictionary<string, string> Metadata { get; set; } = new();
        }

        /// <summary>
        /// Represents a webhook payload from a messaging service.
        /// </summary>
        public sealed class MessageWebhookPayload
        {
            public string MessageId { get; set; } = string.Empty;
            public string ChannelId { get; set; } = string.Empty;
            public string UserId { get; set; } = string.Empty;
            public string Content { get; set; } = string.Empty;
            public DateTime Timestamp { get; set; }
            public List<Attachment> Attachments { get; set; } = new();
        }

        /// <summary>
        /// Attachment in a message.
        /// </summary>
        public sealed class Attachment
        {
            public string Id { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public string Url { get; set; } = string.Empty;
            public long Size { get; set; }
        }

        [Test]
        public void GivenValidPaymentWebhook_WhenValidatingSignature_ThenValidationSucceeds()
        {
            // Arrange - Simulate receiving a webhook from a payment provider
            var payload = new PaymentWebhookPayload
            {
                EventId = "evt_1234567890",
                EventType = "payment.succeeded",
                CreatedAt = DateTime.UtcNow,
                Data = new PaymentData
                {
                    PaymentId = "pay_abcdef123456",
                    CustomerId = "cus_customer123",
                    Amount = 99.99m,
                    Currency = "USD",
                    Status = "succeeded",
                    Metadata = new Dictionary<string, string>
                    {
                        { "order_id", "order_789" },
                        { "product_id", "prod_premium" }
                    }
                }
            };

            // Generate signature (as the payment provider would)
            string signature = HmacEncoder.GenerateToken(payload, WebhookSecret);

            // Act - Validate the webhook (as our application would)
            bool isValid = HmacValidator.IsTokenValid(signature, payload, WebhookSecret);

            // Assert
            Assert.That(isValid, Is.True, "Valid webhook signature should pass validation");
        }

        [Test]
        public void GivenTamperedPaymentWebhook_WhenValidatingSignature_ThenValidationFails()
        {
            // Arrange
            var originalPayload = new PaymentWebhookPayload
            {
                EventId = "evt_1234567890",
                EventType = "payment.succeeded",
                CreatedAt = DateTime.UtcNow,
                Data = new PaymentData
                {
                    PaymentId = "pay_abcdef123456",
                    CustomerId = "cus_customer123",
                    Amount = 99.99m,
                    Currency = "USD",
                    Status = "succeeded"
                }
            };

            string signature = HmacEncoder.GenerateToken(originalPayload, WebhookSecret);

            // Act - Tamper with the payload (simulate attacker modifying the amount)
            var tamperedPayload = new PaymentWebhookPayload
            {
                EventId = originalPayload.EventId,
                EventType = originalPayload.EventType,
                CreatedAt = originalPayload.CreatedAt,
                Data = new PaymentData
                {
                    PaymentId = originalPayload.Data.PaymentId,
                    CustomerId = originalPayload.Data.CustomerId,
                    Amount = 9999.99m, // Changed amount!
                    Currency = originalPayload.Data.Currency,
                    Status = originalPayload.Data.Status
                }
            };

            bool isValid = HmacValidator.IsTokenValid(signature, tamperedPayload, WebhookSecret);

            // Assert
            Assert.That(isValid, Is.False, "Tampered webhook should fail validation");
        }

        [Test]
        public void GivenReplayedWebhook_WhenValidatingSignature_ThenValidationSucceeds()
        {
            // Arrange
            var payload = new PaymentWebhookPayload
            {
                EventId = "evt_1234567890",
                EventType = "payment.succeeded",
                CreatedAt = DateTime.UtcNow,
                Data = new PaymentData
                {
                    PaymentId = "pay_abcdef123456",
                    CustomerId = "cus_customer123",
                    Amount = 99.99m,
                    Currency = "USD",
                    Status = "succeeded"
                }
            };

            string signature = HmacEncoder.GenerateToken(payload, WebhookSecret);

            // Act - Simulate legitimate webhook retry (same payload, same signature)
            bool isValid1 = HmacValidator.IsTokenValid(signature, payload, WebhookSecret);
            bool isValid2 = HmacValidator.IsTokenValid(signature, payload, WebhookSecret);

            // Assert
            Assert.That(isValid1, Is.True);
            Assert.That(isValid2, Is.True);
        }

        [Test]
        public void GivenMessageWebhookWithAttachments_WhenValidatingSignature_ThenValidationSucceeds()
        {
            // Arrange
            var payload = new MessageWebhookPayload
            {
                MessageId = "msg_1234567890",
                ChannelId = "ch_general",
                UserId = "user_abc123",
                Content = "Hello, world! Check out this file.",
                Timestamp = DateTime.UtcNow,
                Attachments = new List<Attachment>
                {
                    new Attachment
                    {
                        Id = "att_1",
                        Type = "file",
                        Url = "https://cdn.example.com/files/document.pdf",
                        Size = 1024576
                    },
                    new Attachment
                    {
                        Id = "att_2",
                        Type = "image",
                        Url = "https://cdn.example.com/images/photo.png",
                        Size = 2048576
                    }
                }
            };

            // Act
            string signature = HmacEncoder.GenerateToken(payload, WebhookSecret);
            bool isValid = HmacValidator.IsTokenValid(signature, payload, WebhookSecret);

            // Assert
            Assert.That(isValid, Is.True);
        }

        [Test]
        public void GivenWebhookWithWrongSecret_WhenValidatingSignature_ThenValidationFails()
        {
            // Arrange
            var payload = new PaymentWebhookPayload
            {
                EventId = "evt_1234567890",
                EventType = "payment.succeeded",
                CreatedAt = DateTime.UtcNow,
                Data = new PaymentData
                {
                    PaymentId = "pay_abcdef123456",
                    CustomerId = "cus_customer123",
                    Amount = 99.99m,
                    Currency = "USD",
                    Status = "succeeded"
                }
            };

            string signature = HmacEncoder.GenerateToken(payload, WebhookSecret);
            string wrongSecret = "WrongWebhookSecret-2026-Invalid!";

            // Act
            bool isValid = HmacValidator.IsTokenValid(signature, payload, wrongSecret);

            // Assert
            Assert.That(isValid, Is.False, "Webhook signed with different secret should fail validation");
        }

        [Test]
        public void GivenEmptyWebhookPayload_WhenGeneratingSignature_ThenSignatureIsGenerated()
        {
            // Arrange
            var payload = new PaymentWebhookPayload();

            // Act
            string signature = HmacEncoder.GenerateToken(payload, WebhookSecret);
            bool isValid = HmacValidator.IsTokenValid(signature, payload, WebhookSecret);

            // Assert
            Assert.That(signature, Is.Not.Null.And.Not.Empty);
            Assert.That(isValid, Is.True);
        }
    }
}