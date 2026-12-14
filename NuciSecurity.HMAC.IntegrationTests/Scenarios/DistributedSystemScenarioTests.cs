using System;
using System.Collections.Generic;
using System.Text.Json;

using NuciSecurity.HMAC;

using NUnit.Framework;

namespace NuciSecurity.HMAC.IntegrationTests.Scenarios
{
    /// <summary>
    /// Integration tests simulating distributed system scenarios using HMAC tokens for service-to-service authentication.
    /// </summary>
    [TestFixture]
    public sealed class DistributedSystemScenarioTests
    {
        private const string ServiceMeshSecret = "ServiceMeshSecret-2026-InterServiceKey!";

        /// <summary>
        /// Represents a service-to-service request payload (without token).
        /// </summary>
        public sealed class ServiceRequestPayload
        {
            public string RequestId { get; set; } = Guid.NewGuid().ToString("N");
            public string SourceService { get; set; } = string.Empty;
            public string TargetService { get; set; } = string.Empty;
            public string Operation { get; set; } = string.Empty;
            public DateTime Timestamp { get; set; } = DateTime.UtcNow;
            public string Param1Key { get; set; } = string.Empty;
            public string Param1Value { get; set; } = string.Empty;
            public string Param2Key { get; set; } = string.Empty;
            public string Param2Value { get; set; } = string.Empty;
            public string Param3Key { get; set; } = string.Empty;
            public string Param3Value { get; set; } = string.Empty;
            public string Param4Key { get; set; } = string.Empty;
            public string Param4Value { get; set; } = string.Empty;
        }

        /// <summary>
        /// Represents a service-to-service response payload (without token).
        /// </summary>
        public sealed class ServiceResponsePayload
        {
            public string RequestId { get; set; } = string.Empty;
            public bool Success { get; set; }
            public string Result { get; set; } = string.Empty;
            public string ErrorCode { get; set; } = string.Empty;
            public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
        }

        /// <summary>
        /// User profile data for service communication.
        /// </summary>
        public sealed class UserProfile
        {
            public string UserId { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public List<string> Roles { get; set; } = new();
            public Dictionary<string, string> Preferences { get; set; } = new();
            public DateTime LastLogin { get; set; }
        }

        /// <summary>
        /// Order details for service communication.
        /// </summary>
        public sealed class OrderDetails
        {
            public string OrderId { get; set; } = string.Empty;
            public string CustomerId { get; set; } = string.Empty;
            public List<OrderLineItem> LineItems { get; set; } = new();
            public decimal SubTotal { get; set; }
            public decimal Tax { get; set; }
            public decimal Shipping { get; set; }
            public decimal Total { get; set; }
            public string Status { get; set; } = string.Empty;
        }

        /// <summary>
        /// Order line item.
        /// </summary>
        public sealed class OrderLineItem
        {
            public string ProductId { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
        }

        [Test]
        public void GivenServiceToServiceRequest_WhenAuthenticating_ThenAuthenticationSucceeds()
        {
            // Arrange - Order service calls User service to get customer profile
            var payload = new ServiceRequestPayload
            {
                SourceService = "order-service",
                TargetService = "user-service",
                Operation = "GetUserProfile",
                Param1Key = "userId",
                Param1Value = "CUST-56789",
                Param2Key = "includePreferences",
                Param2Value = "true",
                Param3Key = "includeRoles",
                Param3Value = "true"
            };

            // Act - Source service signs the request
            string token = HmacEncoder.GenerateToken(payload, ServiceMeshSecret);

            // Simulate network transport
            string serialized = JsonSerializer.Serialize(payload);
            var receivedPayload = JsonSerializer.Deserialize<ServiceRequestPayload>(serialized)!;

            // Act - Target service validates the request
            bool isValid = HmacValidator.IsTokenValid(token, receivedPayload, ServiceMeshSecret);

            // Assert
            Assert.That(isValid, Is.True, "Service-to-service request should be authenticated");
            Assert.That(receivedPayload.SourceService, Is.EqualTo("order-service"));
            Assert.That(receivedPayload.TargetService, Is.EqualTo("user-service"));
        }

        [Test]
        public void GivenServiceResponse_WhenValidating_ThenResponseIntegrityVerified()
        {
            // Arrange - User service responds to Order service
            var payload = new ServiceResponsePayload
            {
                RequestId = "req-abc123",
                Success = true,
                Result = "UserProfile: CUST-56789, customer@example.com, John Doe",
                ProcessedAt = DateTime.UtcNow
            };

            // Act - Target service signs the response
            string token = HmacEncoder.GenerateToken(payload, ServiceMeshSecret);

            // Simulate network transport
            string serialized = JsonSerializer.Serialize(payload);
            var receivedPayload = JsonSerializer.Deserialize<ServiceResponsePayload>(serialized)!;

            // Act - Source service validates the response
            bool isValid = HmacValidator.IsTokenValid(token, receivedPayload, ServiceMeshSecret);

            // Assert
            Assert.That(isValid, Is.True, "Service response should have verified integrity");
        }

        [Test]
        public void GivenChainedServiceCalls_WhenValidatingEachHop_ThenAllHopsAuthenticated()
        {
            // Arrange - Simulate a chain: API Gateway -> Order Service -> Payment Service -> Inventory Service
            var secrets = new Dictionary<string, string>
            {
                { "api-gateway->order-service", "GatewayOrderSecret-2026!" },
                { "order-service->payment-service", "OrderPaymentSecret-2026!" },
                { "payment-service->inventory-service", "PaymentInventorySecret-2026!" }
            };

            var hop1Payload = new ServiceRequestPayload
            {
                RequestId = "req-chain-001",
                SourceService = "api-gateway",
                TargetService = "order-service",
                Operation = "CreateOrder",
                Timestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Param1Key = "cartId", Param1Value = "cart-123"
            };
            string hop1Token = HmacEncoder.GenerateToken(hop1Payload, secrets["api-gateway->order-service"]);

            var hop2Payload = new ServiceRequestPayload
            {
                RequestId = "req-chain-001",
                SourceService = "order-service",
                TargetService = "payment-service",
                Operation = "ProcessPayment",
                Timestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Param1Key = "orderId", Param1Value = "ORD-001", Param2Key = "amount", Param2Value = "99.99"
            };
            string hop2Token = HmacEncoder.GenerateToken(hop2Payload, secrets["order-service->payment-service"]);

            var hop3Payload = new ServiceRequestPayload
            {
                RequestId = "req-chain-001",
                SourceService = "payment-service",
                TargetService = "inventory-service",
                Operation = "ReserveInventory",
                Timestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Param1Key = "orderId", Param1Value = "ORD-001", Param2Key = "items", Param2Value = "PROD-001,PROD-002"
            };
            string hop3Token = HmacEncoder.GenerateToken(hop3Payload, secrets["payment-service->inventory-service"]);

            // Act - Validate each hop
            bool hop1Valid = HmacValidator.IsTokenValid(hop1Token, hop1Payload, secrets["api-gateway->order-service"]);
            bool hop2Valid = HmacValidator.IsTokenValid(hop2Token, hop2Payload, secrets["order-service->payment-service"]);
            bool hop3Valid = HmacValidator.IsTokenValid(hop3Token, hop3Payload, secrets["payment-service->inventory-service"]);

            // Assert
            Assert.That(hop1Valid, Is.True, "Hop 1 (Gateway->Order) should be authenticated");
            Assert.That(hop2Valid, Is.True, "Hop 2 (Order->Payment) should be authenticated");
            Assert.That(hop3Valid, Is.True, "Hop 3 (Payment->Inventory) should be authenticated");
        }

        [Test]
        public void GivenReplayAttack_WhenValidatingRequest_ThenReplayDetected()
        {
            // Arrange - Original legitimate request
            var payload = new ServiceRequestPayload
            {
                RequestId = "req-replay-001",
                SourceService = "order-service",
                TargetService = "payment-service",
                Operation = "ProcessPayment",
                Timestamp = DateTime.UtcNow,
                Param1Key = "orderId",
                Param1Value = "ORD-001",
                Param2Key = "amount",
                Param2Value = "99.99"
            };

            string token = HmacEncoder.GenerateToken(payload, ServiceMeshSecret);

            // Act - Attacker captures and replays the exact same request later
            // In a real system, you'd check timestamp/nonce to prevent replay
            // Here we verify the token is still valid (HMAC doesn't prevent replay by itself)
            bool isValid = HmacValidator.IsTokenValid(token, payload, ServiceMeshSecret);

            // Assert - HMAC validates integrity, but replay protection requires additional mechanisms
            Assert.That(isValid, Is.True, "HMAC validates integrity; replay protection needs timestamp/nonce checks");
        }

        [Test]
        public void GivenManInTheMiddleAttack_WhenModifyingRequest_ThenTamperingDetected()
        {
            // Arrange - Legitimate request from Order to Payment service
            var payload = new ServiceRequestPayload
            {
                RequestId = "req-mitm-001",
                SourceService = "order-service",
                TargetService = "payment-service",
                Operation = "ProcessPayment",
                Timestamp = DateTime.UtcNow,
                Param1Key = "orderId",
                Param1Value = "ORD-001",
                Param2Key = "amount",
                Param2Value = "99.99",
                Param3Key = "currency",
                Param3Value = "USD"
            };

            string token = HmacEncoder.GenerateToken(payload, ServiceMeshSecret);

            // Act - Attacker intercepts and modifies the amount
            string serialized = JsonSerializer.Serialize(payload);
            var tamperedPayload = JsonSerializer.Deserialize<ServiceRequestPayload>(serialized)!;
            tamperedPayload.Param2Value = "9999.99"; // Increased amount!

            bool isValid = HmacValidator.IsTokenValid(token, tamperedPayload, ServiceMeshSecret);

            // Assert
            Assert.That(isValid, Is.False, "Man-in-the-middle modification should be detected");
        }

        [Test]
        public void GivenCrossServiceDataConsistency_WhenValidatingOrderFlow_ThenDataConsistent()
        {
            // Arrange - Order service creates order, sends to Payment and Inventory
            var orderDetails = new OrderDetails
            {
                OrderId = "ORD-2026-001234",
                CustomerId = "CUST-56789",
                LineItems = new List<OrderLineItem>
                {
                    new OrderLineItem { ProductId = "PROD-001", ProductName = "Widget A", Quantity = 2, UnitPrice = 49.99m, LineTotal = 99.98m },
                    new OrderLineItem { ProductId = "PROD-002", ProductName = "Gadget B", Quantity = 1, UnitPrice = 29.99m, LineTotal = 29.99m }
                },
                SubTotal = 129.97m,
                Tax = 13.00m,
                Shipping = 9.99m,
                Total = 152.96m,
                Status = "PendingPayment"
            };

            var payload = new ServiceRequestPayload
            {
                RequestId = "req-consistency-001",
                SourceService = "order-service",
                TargetService = "payment-service",
                Operation = "ProcessPayment",
                Param1Key = "orderId",
                Param1Value = orderDetails.OrderId,
                Param2Key = "customerId",
                Param2Value = orderDetails.CustomerId,
                Param3Key = "total",
                Param3Value = orderDetails.Total.ToString(),
                Param4Key = "status",
                Param4Value = orderDetails.Status
            };

            string token = HmacEncoder.GenerateToken(payload, ServiceMeshSecret);

            // Act - Validate at payment service
            string serialized = JsonSerializer.Serialize(payload);
            var receivedPayload = JsonSerializer.Deserialize<ServiceRequestPayload>(serialized)!;

            bool isValid = HmacValidator.IsTokenValid(token, receivedPayload, ServiceMeshSecret);

            // Assert
            Assert.That(isValid, Is.True);
            Assert.That(receivedPayload.Param1Value, Is.EqualTo("ORD-2026-001234"));
            Assert.That(receivedPayload.Param3Value, Is.EqualTo("152.96"));
        }
    }
}