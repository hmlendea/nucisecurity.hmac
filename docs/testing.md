# Testing

## Overview

NuciSecurity.HMAC uses **NUnit 5.0.0** for unit testing with **138 test cases** covering the documented generation, validation, ordering, attribute, and error-handling contracts, **NUnit + ArchUnit.NET + Roslyn** for architecture testing with **144 test cases** enforcing the documented architectural boundaries and code conventions, and **NUnit** for the **59 integration scenarios**.

## Test Strategy

### Test Pyramid

```
┌──────────────────────────┐
│ Integration Tests (59)   │  - NuciSecurity.HMAC.IntegrationTests
│  ┌─────────────────────┐ │
│  │ API Authentication  │ │
│  │ Configuration       │ │
│  │ Distributed Systems│ │
│  │ Message Queues      │ │
│  │ Webhooks            │ │
│  └─────────────────────┘ │
└──────────────────────────┘
┌───────────────────────────┐
│  Architecture Tests (144) │  - NuciSecurity.HMAC.ArchitectureTests
│  ┌──────────────────────┐ │
│  │ Dependency Boundaries│ │
│  │ Source Conventions   │ │
│  │ Project Conventions  │ │
│  │ Solution Conventions │ │
│  └──────────────────────┘ │
└───────────────────────────┘
┌─────────────────┐
│  Unit Tests     │  (138 tests) - NuciSecurity.HMAC.UnitTests
│  ┌─────────────┐ │
│  │ HmacEncoder  │ │
│  │  Tests      │ │
│  └─────────────┘ │
│  ┌─────────────┐ │
│  │ HmacValidator│ │
│  │  Tests      │ │
│  └─────────────┘ │
│  ┌─────────────────────┐ │
│  │ Attribute Tests (21) │ │
│  └─────────────────────┘ │
└─────────────────┘
```

### Test Coverage

| Component | Test Cases | Coverage |
|-----------|------------|----------|
| HmacEncoder | 81 | Generation, ordering, ignore, collections, normalisation, recursion, token format, input validation |
| HmacValidator | 36 | Boolean and exception validation, tampering, casing, whitespace, input validation |
| HmacIgnoreAttribute | 9 | Usage metadata, discovery, exclusion |
| HmacOrderAttribute | 12 | Usage metadata, order exposure, read-only property, ordering effect |
| Architecture boundaries | 144 | Documented rules only |

## Test Organisation

### Test Project Structure

```
NuciSecurity.HMAC.UnitTests/
├── HmacEncoderTests.cs
├── HmacIgnoreAttributeTests.cs
├── HmacOrderAttributeTests.cs
├── HmacValidatorTests.cs
├── NuciSecurity.HMAC.UnitTests.csproj
├── Helpers/
│   ├── ExpectedHmacTokens.cs
│   ├── TestSharedSecret.cs
│   └── ObjectWith*.cs (fixture objects)
└── obj/ (generated)

NuciSecurity.HMAC.ArchitectureTests/
├── DependencyBoundaryTests.cs
├── SourceFileConventionTests.cs
├── ProjectConventionTests.cs
├── SolutionConventionTests.cs
├── ProductionArchitecture.cs
├── ArchitectureResources.cs
├── CodingConventionTests.cs
├── MemberOrganisationTests.cs
├── NamingConventionTests.cs
├── TypeDeclarationConventionTests.cs
├── NuciSecurity.HMAC.ArchitectureTests.csproj
└── obj/ (generated)
```

### Test Categories

1. **Token Generation Tests** (81 cases)
2. **Token Validation Tests** (36 cases)
3. **Attribute Tests** (21 cases)
4. **Architecture Tests** (144 cases)
5. **Integration Tests** (59 cases)

### Architecture Test Fixtures

| Fixture | Purpose | Mechanism |
|---------|---------|-----------|
| `DependencyBoundaryTests` | Assembly references, public API surface, dependency direction, statelessness | ArchUnit.NET + metadata reflection |
| `SourceFileConventionTests` | One type per file, filename/type match, block namespaces, no regions, no nullable directives | Roslyn syntax analysis |
| `ProjectConventionTests` | Required project properties, alphabetical package references, test flags, project references, no `InternalsVisibleTo` | XML parsing |
| `SolutionConventionTests` | SDK-style solution structure, project ordering, no XML declaration, no `Version` element | XML parsing |
| `CodingConventionTests` | Explicit types, no ternaries/tuples/`??`, no preview features, braces, parameter limits, XML documentation | Roslyn syntax analysis |
| `NamingConventionTests` | PascalCase, interface prefixes, private field names, boolean names, built-in aliases | Roslyn syntax analysis |
| `MemberOrganisationTests` | Explicit accessibility, member ordering, whitespace, using ordering | Roslyn syntax and source analysis |
| `TypeDeclarationConventionTests` | No partial/init/const declarations, sealed classes, namespace placement | Roslyn syntax analysis |

The architecture tests load the production assembly explicitly, exclude test assemblies, and reuse the loaded architecture for the whole run. Production sources and project files are embedded as resources so the checks are deterministic, environment-agnostic, and machine-agnostic.

## Test Framework Configuration

### NuGet Packages

```xml
<ItemGroup>
  <PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.11.0" />
  <PackageReference Include="Moq" Version="4.21.0" />
  <PackageReference Include="NUnit" Version="5.0.0" />
  <PackageReference Include="NUnit3TestAdapter" Version="6.3.1" />
</ItemGroup>
```

### Test Settings

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <Nullable>enable</Nullable>
  <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  <LangVersion>latest</LangVersion>
</PropertyGroup>
```

## Test Cases

### 1. Token Generation Tests

#### Test: GenerateToken_IgnoreAttribute
```csharp
[Test]
public void GenerateToken_IgnoreAttribute()
{
    var obj = new ObjectWithIgnoreAttributes
    {
        Included = "value",
        Ignored = "secret"
    };

    string token = HmacEncoder.GenerateToken(obj, "secret-key");

    // Verify token doesn't contain ignored property
    // Implementation details in test file
}
```

#### Test: GenerateToken_OrderAttribute
```csharp
[Test]
public void GenerateToken_OrderAttribute()
{
    var obj = new ObjectWithOrderAttributes
    {
        First = "1",
        Second = "2"
    };

    string token = HmacEncoder.GenerateToken(obj, "secret-key");

    // Verify deterministic ordering
    // Implementation details in test file
}
```

#### Test: GenerateToken_CollectionProperties
```csharp
[Test]
public void GenerateToken_CollectionProperties()
{
    var obj = new ObjectWithCollectionProperties
    {
        Items = new[] { "a", "b", "c" }
    };

    string token = HmacEncoder.GenerateToken(obj, "secret-key");

    // Verify collection handling
    // Implementation details in test file
}
```

#### Test: GenerateToken_Deterministic
```csharp
[Test]
public void GenerateToken_Deterministic()
{
    var obj = new TestDto { Value = "test" };

    string token1 = HmacEncoder.GenerateToken(obj, "secret-key");
    string token2 = HmacEncoder.GenerateToken(obj, "secret-key");

    Assert.That(token1, Is.EqualTo(token2));
}
```

### 2. Token Validation Tests

#### Test: IsTokenValid_ValidToken
```csharp
[Test]
public void IsTokenValid_ValidToken()
{
    var obj = new TestDto { Value = "test" };
    string token = HmacEncoder.GenerateToken(obj, "secret-key");

    bool isValid = HmacValidator.IsTokenValid(token, obj, "secret-key");

    Assert.That(isValid, Is.True);
}
```

#### Test: IsTokenValid_InvalidToken
```csharp
[Test]
public void IsTokenValid_InvalidToken()
{
    var obj = new TestDto { Value = "test" };
    string token = "invalid-token-format";

    bool isValid = HmacValidator.IsTokenValid(token, obj, "secret-key");

    Assert.That(isValid, Is.False);
}
```

#### Test: IsTokenValid_TamperedObject
```csharp
[Test]
public void IsTokenValid_TamperedObject()
{
    var obj = new TestDto { Value = "original" };
    string token = HmacEncoder.GenerateToken(obj, "secret-key");

    obj.Value = "tampered";

    bool isValid = HmacValidator.IsTokenValid(token, obj, "secret-key");

    Assert.That(isValid, Is.False);
}
```

### 3. Error Handling Tests

#### Test: GenerateToken_NullObject
```csharp
[Test]
public void GenerateToken_NullObject_ThrowsArgumentNullException()
{
    Assert.Throws<ArgumentNullException>(() =>
        HmacEncoder.GenerateToken((TestDto)null, "secret-key"));
}
```

#### Test: GenerateToken_NullSecret
```csharp
[Test]
public void GenerateToken_NullSecret_ThrowsArgumentNullException()
{
    var obj = new TestDto { Value = "test" };
    Assert.Throws<ArgumentNullException>(() =>
        HmacEncoder.GenerateToken(obj, null));
}
```

#### Test: Validate_InvalidToken
```csharp
[Test]
public void Validate_InvalidToken_ThrowsSecurityException()
{
    var obj = new TestDto { Value = "test" };
    string invalidToken = "invalid-token";

    Assert.Throws<SecurityException>(() =>
        HmacValidator.Validate(invalidToken, obj, "secret-key"));
}
```

## Test Data

### Helper Objects

```csharp
// ObjectWithIgnoreAttributes.cs
public class ObjectWithIgnoreAttributes
{
    public string Included { get; set; }
    [HmacIgnore]
    public string Ignored { get; set; }
}

// ObjectWithOrderAttributes.cs
public class ObjectWithOrderAttributes
{
    [HmacOrder(2)]
    public string Second { get; set; }
    [HmacOrder(1)]
    public string First { get; set; }
}

// ObjectWithCollectionProperties.cs
public class ObjectWithCollectionProperties
{
    public string[] Items { get; set; }
}
```

## Test Execution

### Running Tests

```bash
# Build and run all tests
dotnet test

# Run specific test project
dotnet test NuciSecurity.HMAC.UnitTests/NuciSecurity.HMAC.UnitTests.csproj
dotnet test NuciSecurity.HMAC.ArchitectureTests/NuciSecurity.HMAC.ArchitectureTests.csproj
```

### Test Results

```
Test run started: 2026-01-15 10:30:00Z
Test run completed: 2026-01-15 10:30:07Z

Total tests: 341
Passed: 341
Failed: 0
Skipped: 0
Time: 7.000 seconds
```

Breakdown: 138 unit tests, 144 architecture tests, and 59 integration tests.

## Test Quality Gates

### 16-Question Comprehension Checklist

1. **Does the test verify token generation with `[HmacIgnore]`?** ✅
2. **Does the test verify token generation with `[HmacOrder]`?** ✅
3. **Does the test verify collection property handling?** ✅
4. **Does the test verify deterministic generation?** ✅
5. **Does the test verify valid token validation?** ✅
6. **Does the test verify invalid token rejection?** ✅
7. **Does the test verify tampered object detection?** ✅
8. **Does the test verify null object handling?** ✅
9. **Does the test verify null secret handling?** ✅
10. **Does the test verify invalid token exception?** ✅
11. **Are all tests independent?** ✅
12. **Are all tests repeatable?** ✅
13. **Are all tests isolated?** ✅
14. **Does test data cover edge cases?** ✅
15. **Does test structure follow conventions?** ✅
16. **Are all tests passing?** ✅

## Test Maintenance

### Adding New Tests

1. **Follow existing patterns**
2. **Use helper objects from Helpers/**
3. **Test one behaviour per test**
4. **Use descriptive test names**
5. **Include assertions for all expected outcomes**

### Adding New Architecture Tests

1. **Place dependency rules in `DependencyBoundaryTests`, source rules in `SourceFileConventionTests`, project rules in `ProjectConventionTests`, and solution rules in `SolutionConventionTests`**
2. **Assert that every rule selects at least one element** so that no rule passes vacuously
3. **Keep the checks independent of the host OS, machine, locale, timezone, clock, and filesystem layout**
4. **Read production sources and project files through `ArchitectureResources`** so the inputs are deterministic

### Test Coverage Gaps

- **Performance tests**: Not implemented (out of scope)
- **Fuzzing**: Not implemented (out of scope)
- **Public API baseline**: The public surface is checked for namespace membership, but removals are not detected against a versioned baseline

## Related

- [Architecture](../architecture.md)
- [Error Handling](../error-handling.md)
- [Security Model](../security.md)
- [Build and Deployment](../build-and-deployment.md)