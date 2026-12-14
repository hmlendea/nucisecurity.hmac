using System;
using System.Collections.Generic;
using System.Text.Json;

using NuciSecurity.HMAC;

using NUnit.Framework;

namespace NuciSecurity.HMAC.IntegrationTests.Scenarios
{
    /// <summary>
    /// Integration tests simulating message queue scenarios using HMAC tokens for message integrity.
    /// </summary>
    [TestFixture]
    public sealed class MessageQueueScenarioTests
    {
        private const string QueueSecretKey = "MessageQueueSecret-2026-SecureKey!";

        /// <summary>
        /// Represents a message payload for queue-based communication (without token).
        /// </summary>
        public sealed class MessagePayload<T>
        {
            public string MessageId { get; set; } = Guid.NewGuid().ToString("N");
            public string MessageType { get; set; } = typeof(T).Name;
            public DateTime EnqueuedAt { get; set; } = DateTime.UtcNow;
            public string CorrelationId { get; set; } = string.Empty;
            public string CausationId { get; set; } = string.Empty;
            public T Payload { get; set; } = default!;
            public Dictionary<string, string> Headers { get; set; } = new();
        }

        /// <summary>
        /// Order created event payload.
        /// </summary>
        public sealed class OrderCreatedEvent
        {
            public string OrderId { get; set; } = string.Empty;
            public string CustomerId { get; set; } = string.Empty;
            public List<OrderItem> Items { get; set; } = new();
            public decimal TotalAmount { get; set; }
            public string Currency { get; set; } = "USD";
            public ShippingAddress ShippingAddress { get; set; } = new();
        }

        /// <summary>
        /// Order item.
        /// </summary>
        public sealed class OrderItem
        {
            public string ProductId { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal TotalPrice { get; set; }
        }

        /// <summary>
        /// Shipping address.
        /// </summary>
        public sealed class ShippingAddress
        {
            public string Street { get; set; } = string.Empty;
            public string City { get; set; } = string.Empty;
            public string State { get; set; } = string.Empty;
            public string PostalCode { get; set; } = string.Empty;
            public string Country { get; set; } = string.Empty;
        }

        /// <summary>
        /// Inventory reservation command.
        /// </summary>
        public sealed class ReserveInventoryCommand
        {
            public string ReservationId { get; set; } = Guid.NewGuid().ToString("N");
            public string OrderId { get; set; } = string.Empty;
            public List<InventoryItem> Items { get; set; } = new();
            public DateTime ExpiresAt { get; set; }
        }

        /// <summary>
        /// Inventory item for reservation.
        /// </summary>
        public sealed class InventoryItem
        {
            public string ProductId { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public string WarehouseId { get; set; } = string.Empty;
        }

        [Test]
        public void GivenOrderCreatedEvent_WhenPublishingToQueue_ThenMessageIntegrityIsVerified()
        {
            // Arrange - Producer creates an order event
            var orderEvent = new OrderCreatedEvent
            {
                OrderId = "ORD-2026-001234",
                CustomerId = "CUST-56789",
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = "PROD-001",
                        ProductName = "Premium Widget",
                        Quantity = 2,
                        UnitPrice = 49.99m,
                        TotalPrice = 99.98m
                    },
                    new OrderItem
                    {
                        ProductId = "PROD-002",
                        ProductName = "Standard Gadget",
                        Quantity = 1,
                        UnitPrice = 29.99m,
                        TotalPrice = 29.99m
                    }
                },
                TotalAmount = 129.97m,
                Currency = "USD",
                ShippingAddress = new ShippingAddress
                {
                    Street = "123 Main St",
                    City = "Springfield",
                    State = "IL",
                    PostalCode = "62701",
                    Country = "USA"
                }
            };

            var payload = new MessagePayload<OrderCreatedEvent>
            {
                MessageType = "OrderCreatedEvent",
                CorrelationId = "corr-abc123",
                Payload = orderEvent
            };

            // Act - Producer signs the message
            string token = HmacEncoder.GenerateToken(payload, QueueSecretKey);

            // Simulate message transport (serialization/deserialization)
            string serialized = JsonSerializer.Serialize(payload);
            var receivedPayload = JsonSerializer.Deserialize<MessagePayload<OrderCreatedEvent>>(serialized)!;

            // Act - Consumer verifies the message
            bool isValid = HmacValidator.IsTokenValid(token, receivedPayload, QueueSecretKey);

            // Assert
            Assert.That(isValid, Is.True, "Message integrity should be verified after transport");
            Assert.That(receivedPayload.Payload.OrderId, Is.EqualTo(orderEvent.OrderId));
            Assert.That(receivedPayload.Payload.Items.Count, Is.EqualTo(2));
        }

        [Test]
        public void GivenTamperedMessageInQueue_WhenConsuming_ThenIntegrityCheckFails()
        {
            // Arrange
            var command = new ReserveInventoryCommand
            {
                ReservationId = "RES-2026-001",
                OrderId = "ORD-2026-001234",
                Items = new List<InventoryItem>
                {
                    new InventoryItem { ProductId = "PROD-001", Quantity = 2, WarehouseId = "WH-001" }
                },
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };

            var payload = new MessagePayload<ReserveInventoryCommand>
            {
                MessageType = "ReserveInventoryCommand",
                CorrelationId = "corr-abc123",
                Payload = command
            };

            string token = HmacEncoder.GenerateToken(payload, QueueSecretKey);

            // Act - Simulate malicious tampering in transit
            string serialized = JsonSerializer.Serialize(payload);
            var receivedPayload = JsonSerializer.Deserialize<MessagePayload<ReserveInventoryCommand>>(serialized)!;

            // Tamper with the payload (increase quantity)
            receivedPayload.Payload.Items[0].Quantity = 999;

            bool isValid = HmacValidator.IsTokenValid(token, receivedPayload, QueueSecretKey);

            // Assert
            Assert.That(isValid, Is.False, "Tampered message should fail integrity check");
        }

        [Test]
        public void GivenMessageWithModifiedHeaders_WhenConsuming_ThenIntegrityCheckFails()
        {
            // Arrange
            var orderEvent = new OrderCreatedEvent
            {
                OrderId = "ORD-2026-001234",
                CustomerId = "CUST-56789",
                TotalAmount = 129.97m
            };

            var payload = new MessagePayload<OrderCreatedEvent>
            {
                MessageType = "OrderCreatedEvent",
                CorrelationId = "corr-abc123",
                Payload = orderEvent,
                Headers = new Dictionary<string, string>
                {
                    { "source", "order-service" },
                    { "version", "1.0" },
                    { "priority", "high" }
                }
            };

            string token = HmacEncoder.GenerateToken(payload, QueueSecretKey);

            // Act - Tamper with headers
            string serialized = JsonSerializer.Serialize(payload);
            var receivedPayload = JsonSerializer.Deserialize<MessagePayload<OrderCreatedEvent>>(serialized)!;
            receivedPayload.Headers["priority"] = "low"; // Changed priority

            bool isValid = HmacValidator.IsTokenValid(token, receivedPayload, QueueSecretKey);

            // Assert
            Assert.That(isValid, Is.False, "Modified headers should fail integrity check");
        }

        [Test]
        public void GivenMultipleMessages_WhenProcessingInBatch_ThenAllIntegrityChecksPass()
        {
            // Arrange - Producer creates multiple messages
            var messages = new List<(MessagePayload<OrderCreatedEvent> Payload, string Token)>();

            for (int i = 1; i <= 10; i++)
            {
                var orderEvent = new OrderCreatedEvent
                {
                    OrderId = $"ORD-2026-{i:D6}",
                    CustomerId = $"CUST-{1000 + i}",
                    TotalAmount = 100.00m + i
                };

                var payload = new MessagePayload<OrderCreatedEvent>
                {
                    MessageType = "OrderCreatedEvent",
                    CorrelationId = $"corr-batch-{i}",
                    Payload = orderEvent
                };

                string token = HmacEncoder.GenerateToken(payload, QueueSecretKey);
                messages.Add((payload, token));
            }

            // Act - Consumer processes all messages
            int validCount = 0;
            foreach (var (payload, token) in messages)
            {
                string serialized = JsonSerializer.Serialize(payload);
                var received = JsonSerializer.Deserialize<MessagePayload<OrderCreatedEvent>>(serialized)!;

                if (HmacValidator.IsTokenValid(token, received, QueueSecretKey))
                {
                    validCount++;
                }
            }

            // Assert
            Assert.That(validCount, Is.EqualTo(10), "All messages should pass integrity check");
        }

        [Test]
        public void GivenMessageWithDifferentSecret_WhenConsuming_ThenIntegrityCheckFails()
        {
            // Arrange
            var orderEvent = new OrderCreatedEvent
            {
                OrderId = "ORD-2026-001234",
                CustomerId = "CUST-56789",
                TotalAmount = 129.97m
            };

            var payload = new MessagePayload<OrderCreatedEvent>
            {
                MessageType = "OrderCreatedEvent",
                Payload = orderEvent
            };

            string wrongSecret = "WrongQueueSecret-2026-Invalid!";
            string token = HmacEncoder.GenerateToken(payload, wrongSecret);

            // Act - Consumer uses correct secret
            bool isValid = HmacValidator.IsTokenValid(token, payload, QueueSecretKey);

            // Assert
            Assert.That(isValid, Is.False, "Message signed with wrong secret should fail validation");
        }
    }
}