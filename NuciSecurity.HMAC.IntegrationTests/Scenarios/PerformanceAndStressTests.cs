using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using NuciSecurity.HMAC;

using NUnit.Framework;

namespace NuciSecurity.HMAC.IntegrationTests.Scenarios
{
    /// <summary>
    /// Performance and stress tests for HMAC token generation and validation.
    /// </summary>
    [TestFixture]
    [Category("Performance")]
    public sealed class PerformanceAndStressTests
    {
        private const string PerformanceSecret = "PerformanceTestSecret-2026-HighPerformanceKey!";

        /// <summary>
        /// Simple DTO for performance testing.
        /// </summary>
        public sealed class PerformanceDto
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public int Value { get; set; }
            public DateTime Timestamp { get; set; }
            public List<string> Tags { get; set; } = new();
            public Dictionary<string, string> Metadata { get; set; } = new();
        }

        /// <summary>
        /// Complex DTO with nested objects for stress testing.
        /// </summary>
        public sealed class ComplexDto
        {
            public string RequestId { get; set; } = string.Empty;
            public UserInfo User { get; set; } = new();
            public OrderInfo Order { get; set; } = new();
            public List<LineItem> Items { get; set; } = new();
            public PaymentInfo Payment { get; set; } = new();
            public ShippingInfo Shipping { get; set; } = new();
            public Dictionary<string, object> Extensions { get; set; } = new();
        }

        public sealed class UserInfo
        {
            public string UserId { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public List<string> Roles { get; set; } = new();
            public AddressInfo Address { get; set; } = new();
        }

        public sealed class AddressInfo
        {
            public string Street { get; set; } = string.Empty;
            public string City { get; set; } = string.Empty;
            public string State { get; set; } = string.Empty;
            public string PostalCode { get; set; } = string.Empty;
            public string Country { get; set; } = string.Empty;
        }

        public sealed class OrderInfo
        {
            public string OrderId { get; set; } = string.Empty;
            public DateTime OrderDate { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal SubTotal { get; set; }
            public decimal Tax { get; set; }
            public decimal Shipping { get; set; }
            public decimal Total { get; set; }
        }

        public sealed class LineItem
        {
            public string ProductId { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
            public Dictionary<string, string> Attributes { get; set; } = new();
        }

        public sealed class PaymentInfo
        {
            public string PaymentId { get; set; } = string.Empty;
            public string Method { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public decimal Amount { get; set; }
            public string Currency { get; set; } = string.Empty;
            public Dictionary<string, string> Details { get; set; } = new();
        }

        public sealed class ShippingInfo
        {
            public string ShippingId { get; set; } = string.Empty;
            public string Carrier { get; set; } = string.Empty;
            public string TrackingNumber { get; set; } = string.Empty;
            public AddressInfo Address { get; set; } = new();
            public DateTime EstimatedDelivery { get; set; }
        }

        [Test]
        public void GivenSimpleObject_WhenGeneratingTokensSequentially_ThenPerformanceIsAcceptable()
        {
            // Arrange
            var dto = new PerformanceDto
            {
                Id = "perf-001",
                Name = "Performance Test Object",
                Value = 42,
                Timestamp = DateTime.UtcNow,
                Tags = new List<string> { "tag1", "tag2", "tag3" },
                Metadata = new Dictionary<string, string>
                {
                    { "key1", "value1" },
                    { "key2", "value2" }
                }
            };

            const int iterations = 10000;
            var stopwatch = Stopwatch.StartNew();

            // Act
            for (int i = 0; i < iterations; i++)
            {
                string token = HmacEncoder.GenerateToken(dto, PerformanceSecret);
                Assert.That(token, Is.Not.Null.And.Not.Empty);
            }

            stopwatch.Stop();

            // Assert
            double tokensPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
            TestContext.WriteLine($"Generated {iterations} tokens in {stopwatch.ElapsedMilliseconds} ms");
            TestContext.WriteLine($"Rate: {tokensPerSecond:F0} tokens/second");

            // Should be able to generate at least 10,000 tokens per second
            Assert.That(tokensPerSecond, Is.GreaterThan(10000), "Token generation should be fast");
        }

        [Test]
        public void GivenSimpleObject_WhenValidatingTokensSequentially_ThenPerformanceIsAcceptable()
        {
            // Arrange
            var dto = new PerformanceDto
            {
                Id = "perf-002",
                Name = "Validation Performance Test",
                Value = 100,
                Timestamp = DateTime.UtcNow,
                Tags = new List<string> { "validation", "performance" },
                Metadata = new Dictionary<string, string> { { "test", "validation" } }
            };

            string token = HmacEncoder.GenerateToken(dto, PerformanceSecret);
            const int iterations = 10000;
            var stopwatch = Stopwatch.StartNew();

            // Act
            for (int i = 0; i < iterations; i++)
            {
                bool isValid = HmacValidator.IsTokenValid(token, dto, PerformanceSecret);
                Assert.That(isValid, Is.True);
            }

            stopwatch.Stop();

            // Assert
            double validationsPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
            TestContext.WriteLine($"Validated {iterations} tokens in {stopwatch.ElapsedMilliseconds} ms");
            TestContext.WriteLine($"Rate: {validationsPerSecond:F0} validations/second");

            // Should be able to validate at least 10,000 tokens per second
            Assert.That(validationsPerSecond, Is.GreaterThan(10000), "Token validation should be fast");
        }

        [Test]
        public void GivenComplexObject_WhenGeneratingTokens_ThenPerformanceIsAcceptable()
        {
            // Arrange
            var dto = CreateComplexDto();

            const int iterations = 1000;
            var stopwatch = Stopwatch.StartNew();

            // Act
            for (int i = 0; i < iterations; i++)
            {
                string token = HmacEncoder.GenerateToken(dto, PerformanceSecret);
                Assert.That(token, Is.Not.Null.And.Not.Empty);
            }

            stopwatch.Stop();

            // Assert
            double tokensPerSecond = iterations / stopwatch.Elapsed.TotalSeconds;
            TestContext.WriteLine($"Generated {iterations} complex tokens in {stopwatch.ElapsedMilliseconds} ms");
            TestContext.WriteLine($"Rate: {tokensPerSecond:F0} tokens/second");

            // Complex objects should still be reasonably fast
            Assert.That(tokensPerSecond, Is.GreaterThan(500), "Complex token generation should be reasonably fast");
        }

        [Test]
        public void GivenMultipleThreads_WhenGeneratingTokensConcurrently_ThenAllSucceed()
        {
            // Arrange
            var dto = new PerformanceDto
            {
                Id = "concurrent-001",
                Name = "Concurrent Test",
                Value = 999,
                Timestamp = DateTime.UtcNow,
                Tags = new List<string> { "concurrent", "thread-safe" },
                Metadata = new Dictionary<string, string> { { "concurrency", "test" } }
            };

            const int threadCount = 10;
            const int iterationsPerThread = 1000;
            var tasks = new Task[threadCount];
            var errors = new System.Collections.Concurrent.ConcurrentBag<Exception>();

            // Act
            for (int t = 0; t < threadCount; t++)
            {
                tasks[t] = Task.Run(() =>
                {
                    try
                    {
                        for (int i = 0; i < iterationsPerThread; i++)
                        {
                            string token = HmacEncoder.GenerateToken(dto, PerformanceSecret);
                            Assert.That(token, Is.Not.Null.And.Not.Empty);

                            bool isValid = HmacValidator.IsTokenValid(token, dto, PerformanceSecret);
                            Assert.That(isValid, Is.True);
                        }
                    }
                    catch (Exception ex)
                    {
                        errors.Add(ex);
                    }
                });
            }

            Task.WaitAll(tasks);

            // Assert
            Assert.That(errors.Count, Is.EqualTo(0), $"Concurrent execution should not produce errors. Errors: {string.Join("; ", errors.Select(e => e.Message))}");
            TestContext.WriteLine($"Completed {threadCount * iterationsPerThread} concurrent operations successfully");
        }

        [Test]
        public void GivenLargeNumberOfUniqueObjects_WhenGeneratingTokens_ThenAllUnique()
        {
            // Arrange
            const int count = 10000;
            var tokens = new HashSet<string>();

            // Act
            for (int i = 0; i < count; i++)
            {
                var dto = new PerformanceDto
                {
                    Id = $"unique-{i}",
                    Name = $"Object {i}",
                    Value = i,
                    Timestamp = DateTime.UtcNow.AddSeconds(i),
                    Tags = new List<string> { $"tag{i % 10}" },
                    Metadata = new Dictionary<string, string> { { "index", i.ToString() } }
                };

                string token = HmacEncoder.GenerateToken(dto, PerformanceSecret);
                tokens.Add(token);
            }

            // Assert - All tokens should be unique (extremely high probability)
            Assert.That(tokens.Count, Is.EqualTo(count), "All tokens should be unique for unique inputs");
        }

        [Test]
        public void GivenRepeatedGeneration_WhenGeneratingSameObject_ThenTokensAreIdentical()
        {
            // Arrange
            var dto = new PerformanceDto
            {
                Id = "deterministic-001",
                Name = "Deterministic Test",
                Value = 12345,
                Timestamp = new DateTime(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc),
                Tags = new List<string> { "deterministic", "repeatable" },
                Metadata = new Dictionary<string, string> { { "test", "determinism" } }
            };

            const int iterations = 1000;
            string firstToken = null!;

            // Act
            for (int i = 0; i < iterations; i++)
            {
                string token = HmacEncoder.GenerateToken(dto, PerformanceSecret);
                if (i == 0)
                {
                    firstToken = token;
                }
                else
                {
                    Assert.That(token, Is.EqualTo(firstToken), $"Token at iteration {i} should match first token");
                }
            }

            // Assert
            Assert.That(firstToken, Is.Not.Null.And.Not.Empty);
            TestContext.WriteLine($"Verified deterministic generation over {iterations} iterations");
        }

        [Test]
        public void GivenMemoryPressure_WhenGeneratingManyTokens_ThenNoMemoryLeaks()
        {
            // Arrange
            var dto = new PerformanceDto
            {
                Id = "memory-001",
                Name = "Memory Test",
                Value = 1,
                Timestamp = DateTime.UtcNow,
                Tags = new List<string> { "memory", "pressure" },
                Metadata = new Dictionary<string, string> { { "test", "memory" } }
            };

            // Force garbage collection before test
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long initialMemory = GC.GetTotalMemory(false);

            // Act - Generate many tokens
            const int iterations = 50000;
            for (int i = 0; i < iterations; i++)
            {
                string token = HmacEncoder.GenerateToken(dto, PerformanceSecret);
                Assert.That(token, Is.Not.Null.And.Not.Empty);

                // Validate every 1000th token
                if (i % 1000 == 0)
                {
                    bool isValid = HmacValidator.IsTokenValid(token, dto, PerformanceSecret);
                    Assert.That(isValid, Is.True);
                }
            }

            // Force garbage collection after test
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long finalMemory = GC.GetTotalMemory(false);
            long memoryIncrease = finalMemory - initialMemory;

            // Assert - Memory increase should be minimal (less than 10MB for this test)
            TestContext.WriteLine($"Initial memory: {initialMemory / 1024 / 1024:F2} MB");
            TestContext.WriteLine($"Final memory: {finalMemory / 1024 / 1024:F2} MB");
            TestContext.WriteLine($"Memory increase: {memoryIncrease / 1024 / 1024:F2} MB");

            Assert.That(memoryIncrease, Is.LessThan(10 * 1024 * 1024), "Memory increase should be minimal");
        }

        private static ComplexDto CreateComplexDto()
        {
            return new ComplexDto
            {
                RequestId = "complex-perf-001",
                User = new UserInfo
                {
                    UserId = "user-12345",
                    Email = "performance.test@example.com",
                    FullName = "Performance Test User",
                    Roles = new List<string> { "user", "premium", "beta-tester" },
                    Address = new AddressInfo
                    {
                        Street = "123 Performance Lane",
                        City = "Benchmark City",
                        State = "CA",
                        PostalCode = "90210",
                        Country = "USA"
                    }
                },
                Order = new OrderInfo
                {
                    OrderId = "ORD-PERF-001",
                    OrderDate = DateTime.UtcNow,
                    Status = "Processing",
                    SubTotal = 299.97m,
                    Tax = 30.00m,
                    Shipping = 15.99m,
                    Total = 345.96m
                },
                Items = new List<LineItem>
                {
                    new LineItem
                    {
                        ProductId = "PROD-001",
                        ProductName = "High Performance Widget",
                        Quantity = 2,
                        UnitPrice = 99.99m,
                        LineTotal = 199.98m,
                        Attributes = new Dictionary<string, string> { { "color", "blue" }, { "size", "large" } }
                    },
                    new LineItem
                    {
                        ProductId = "PROD-002",
                        ProductName = "Optimization Gadget",
                        Quantity = 1,
                        UnitPrice = 99.99m,
                        LineTotal = 99.99m,
                        Attributes = new Dictionary<string, string> { { "version", "2.0" }, { "license", "pro" } }
                    }
                },
                Payment = new PaymentInfo
                {
                    PaymentId = "PAY-PERF-001",
                    Method = "CreditCard",
                    Status = "Authorized",
                    Amount = 345.96m,
                    Currency = "USD",
                    Details = new Dictionary<string, string> { { "last4", "1234" }, { "brand", "Visa" } }
                },
                Shipping = new ShippingInfo
                {
                    ShippingId = "SHIP-PERF-001",
                    Carrier = "FastShip",
                    TrackingNumber = "TRK123456789",
                    Address = new AddressInfo
                    {
                        Street = "123 Performance Lane",
                        City = "Benchmark City",
                        State = "CA",
                        PostalCode = "90210",
                        Country = "USA"
                    },
                    EstimatedDelivery = DateTime.UtcNow.AddDays(2)
                },
                Extensions = new Dictionary<string, object>
                {
                    { "customField1", "customValue1" },
                    { "customField2", 42 },
                    { "customField3", true },
                    { "nestedObject", new { key = "value", number = 123 } }
                }
            };
        }
    }
}