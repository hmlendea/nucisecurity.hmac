# Repository Structure

## Source Tree

```
nucisecurity.hmac/
├── LICENSE
├── NuciExtensions.sln
├── README.md
├── SECURITY.md
├── docs/
│   ├── INDEX.md
│   ├── architecture.md
│   ├── configuration.md
│   ├── dependencies.md
│   ├── error-handling.md
│   ├── security.md
│   ├── testing.md
│   ├── build-and-deployment.md
│   ├── logging.md
│   ├── quick-start.md
│   ├── troubleshooting.md
│   ├── change-guide.md
│   ├── documentation-maintenance.md
│   ├── faq.md
│   ├── ambiguities-and-open-questions.md
│   ├── design-decisions.md
│   ├── concurrency-and-scheduling.md
│   ├── state-and-persistence.md
│   ├── integrations.md
│   ├── repository-overview.md
│   ├── repository-structure.md
│   ├── data-model.md
│   ├── invariants.md
│   ├── api-usage-examples.md
│   ├── api-reference/
│   │   ├── INDEX.md
│   │   ├── hmac-encoder.md
│   │   └── hmac-validator.md
│   ├── components/
│   │   ├── hmac-encoder.md
│   │   ├── hmac-validator.md
│   │   └── attributes.md
│   ├── flows/
│   │   ├── token-generation.md
│   │   └── token-validation.md
│   └── behaviour/
│       ├── token-generation.md
│       └── token-validation.md
├── NuciSecurity.HMAC/
│   ├── HmacEncoder.cs
│   ├── HmacIgnoreAttribute.cs
│   ├── HmacOrderAttribute.cs
│   ├── HmacValidator.cs
│   └── NuciSecurity.HMAC.csproj
├── NuciSecurity.HMAC.ArchitectureTests/
│   ├── DependencyBoundaryTests.cs
│   ├── SourceFileConventionTests.cs
│   ├── ProjectConventionTests.cs
│   ├── SolutionConventionTests.cs
│   ├── ProductionArchitecture.cs
│   ├── ArchitectureResources.cs
│   └── NuciSecurity.HMAC.ArchitectureTests.csproj
└── NuciSecurity.HMAC.UnitTests/
    ├── HmacEncoderTests.cs
    ├── HmacIgnoreAttributeTests.cs
    ├── HmacOrderAttributeTests.cs
    ├── HmacValidatorTests.cs
    ├── NuciSecurity.HMAC.UnitTests.csproj
    └── Helpers/
        ├── ExpectedHmacTokens.cs
        ├── TestSharedSecret.cs
        └── ObjectWith*.cs (fixture objects)
```

### NuciSecurity.HMAC (Main Library)

```
NuciSecurity.HMAC/
├── HmacEncoder.cs          # Core token generation
├── HmacValidator.cs        # Token validation
├── HmacIgnoreAttribute.cs  # [HmacIgnore] attribute
├── HmacOrderAttribute.cs   # [HmacOrder] attribute
└── NuciSecurity.HMAC.csproj
```

**Responsibilities**:
- `HmacEncoder`: Generate deterministic HMAC tokens
- `HmacValidator`: Validate tokens (boolean + exception)
- Attributes: Declarative property configuration

### NuciSecurity.HMAC.UnitTests (Test Project)

```
NuciSecurity.HMAC.UnitTests/
├── HmacEncoderTests.cs                    # 81 test cases
├── HmacIgnoreAttributeTests.cs            # 9 test cases
├── HmacOrderAttributeTests.cs             # 12 test cases
├── HmacValidatorTests.cs                  # 36 test cases
├── NuciSecurity.HMAC.UnitTests.csproj
└── Helpers/
    ├── ExpectedHmacTokens.cs
    ├── TestSharedSecret.cs
    └── ObjectWith*.cs (fixture objects)
```

**Responsibilities**:
- Unit tests for all public API
- Test helper objects for attribute, ordering, collection, and normalisation scenarios
- NUnit 5.x test framework

### NuciSecurity.HMAC.ArchitectureTests (Architecture Test Project)

```
NuciSecurity.HMAC.ArchitectureTests/
├── DependencyBoundaryTests.cs      # ArchUnit.NET dependency rules
├── SourceFileConventionTests.cs    # Roslyn source convention rules
├── ProjectConventionTests.cs       # Project file convention rules
├── SolutionConventionTests.cs      # Solution file convention rules
├── ProductionArchitecture.cs       # Loaded production architecture
├── ArchitectureResources.cs        # Embedded project and source resources
└── NuciSecurity.HMAC.ArchitectureTests.csproj
```

**Responsibilities**:
- Enforce the documented dependency boundaries and public API surface
- Enforce source, project, and solution file conventions
- Fail on any deviation from the documented architecture

## File Descriptions

### Core Library Files

| File | Purpose | Key Types |
|------|---------|-----------|
| `HmacEncoder.cs` | Token generation engine | `HmacEncoder.GenerateToken<T>()` |
| `HmacValidator.cs` | Token validation | `HmacValidator.IsTokenValid<T>()`, `Validate<T>()` |
| `HmacIgnoreAttribute.cs` | Exclude property from token | `[HmacIgnore]` |
| `HmacOrderAttribute.cs` | Control property order | `[HmacOrder(int)]` |

### Test Files

| File | Purpose |
|------|---------|
| `HmacEncoderTests.cs` | The 81 encoder test cases |
| `HmacValidatorTests.cs` | The 36 validator test cases |
| `HmacIgnoreAttributeTests.cs` | The 9 `[HmacIgnore]` metadata cases |
| `HmacOrderAttributeTests.cs` | The 12 `[HmacOrder]` metadata cases |
| `ObjectWithIgnoreAttributes.cs` | Test `[HmacIgnore]` |
| `ObjectWithOrderAttributes.cs` | Test `[HmacOrder]` |
| `ObjectWithCollectionProperties.cs` | Test collections |
| `ObjectWithDifferentOrderAttributes.cs` | Test order variations |

### Architecture Test Files

| File | Purpose |
|------|---------|
| `DependencyBoundaryTests.cs` | ArchUnit.NET rules for assembly, namespace, and state boundaries |
| `SourceFileConventionTests.cs` | Roslyn rules for type-per-file, namespaces, regions, and nullable directives |
| `ProjectConventionTests.cs` | Rules for required project properties, package ordering, and references |
| `SolutionConventionTests.cs` | Rules for the SDK-style solution file structure |
| `ProductionArchitecture.cs` | Explicitly loads the production assembly and reuses the model |
| `ArchitectureResources.cs` | Resolves embedded project and source resources deterministically |

### Documentation Files

| Directory | Purpose |
|-----------|---------|
| `docs/` | Root documentation |
| `docs/api-reference/` | API reference (generated from XML) |
| `docs/components/` | Component deep-dives |
| `docs/flows/` | End-to-end flows |
| `docs/behaviour/` | Behavioural specifications |

## Build Artifacts (Generated)

```
NuciSecurity.HMAC/
├── bin/
│   └── Debug/
│       └── net10.0/
│           ├── NuciSecurity.HMAC.dll
│           ├── NuciSecurity.HMAC.pdb
│           ├── NuciSecurity.HMAC.deps.json
│           ├── NuciSecurity.HMAC.xml
│           └── NuciExtensions.dll
└── obj/
    └── Debug/
        └── net10.0/
            ├── NuciSecurity.HMAC.AssemblyInfo.cs
            ├── NuciSecurity.HMAC.csproj.FileListAbsolute.txt
            └── project.assets.json

NuciSecurity.HMAC.UnitTests/
├── bin/
│   └── Debug/
│       └── net10.0/
│           ├── NuciSecurity.HMAC.UnitTests.dll
│           ├── NuciSecurity.HMAC.UnitTests.pdb
│           ├── NuciSecurity.HMAC.UnitTests.deps.json
│           └── NuciSecurity.HMAC.UnitTests.runtimeconfig.json
└── obj/
    └── Debug/
        └── net10.0/
            └── (similar structure)
```

## Naming Conventions

### Projects
- `NuciSecurity.HMAC` - Main library
- `NuciSecurity.HMAC.UnitTests` - Unit tests

### Namespaces
- `NuciSecurity.HMAC` - All public types

### Files
- PascalCase for C# files: `HmacEncoder.cs`
- PascalCase for test files: `HmacEncoderTests.cs`
- kebab-case for markdown: `token-generation.md`

## Dependency Graph

```
NuciExtensions.sln
├── NuciSecurity.HMAC
│   └── NuciExtensions (5.3.1)  ← NuGet
└── NuciSecurity.HMAC.UnitTests
    ├── NuciSecurity.HMAC       ← ProjectReference
    ├── Microsoft.NET.Test.Sdk  ← NuGet
    ├── Moq                     ← NuGet
    ├── NUnit                   ← NuGet
    └── NUnit3TestAdapter       ← NuGet
```

## Git Ignore Patterns

```gitignore
# Build outputs
bin/
obj/

# IDE
.vs/
*.user
*.suo

# OS
.DS_Store
Thumbs.db

# NuGet
*.nupkg
packages/

# Test results
TestResults/
*.trx
```

## Related

- [Repository Overview](../repository-overview.md)
- [Architecture](../architecture.md)
- [Build and Deployment](../build-and-deployment.md)