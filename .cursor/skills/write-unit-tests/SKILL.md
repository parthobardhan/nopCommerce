---
name: write-unit-tests
description: Write isolated NUnit unit tests for a single nopCommerce class by constructing it directly, with no database and no DI container. Use when asked for unit tests, or for tests of a parser, formatter, extension method, helper, calculator, validator, or domain entity that must run fast.
---

# Write unit tests

A unit test in this repo constructs **one class** with `new` and asserts on its return value. It derives from nothing, touches no database, and resolves nothing from DI. Most `*ServiceTests` files are integration tests despite the name — if the class under test needs `GetService<T>()`, use the `write-integration-tests` skill instead.

Good candidates: extension methods, parsers and serializers, formatters, validators, entity equality, in-memory data structures, HTTP request builders.

## Steps

1. Read the class under test. List every public method and every branch in it — each `if`, `switch`, early return, null guard, and `throw`.
2. Decide whether it is actually unit-testable: can you construct it without a `DbContext`, `IRepository`, or `IWorkContext`? If not, stop and follow `.cursor/skills/write-integration-tests/SKILL.md`.
3. Write the plan first as `behavior -> expected result`, before any code. Include boundaries: zero, negative, null, empty, max, rounding, and culture-specific decimal separators.
4. Create the file at `src/Tests/Nop.Tests/<mirror of the source path>/<Class>Tests.cs`. `Nop.Services/Catalog/X.cs` becomes `Nop.Tests/Nop.Services.Tests/Catalog/XTests.cs`.
5. Run just that fixture and report pass/fail per test.
6. When that fixture has finished, read `.cursor/skills/write-integration-tests/SKILL.md` and follow it for the same behavior. Integration tests run after the unit tests, in the same task.

## Shape

The default: no base class, `[SetUp]` for a fresh instance per test, `_sut` for the subject.

```csharp
using AwesomeAssertions;
using Nop.Core.Infrastructure;
using NUnit.Framework;

namespace Nop.Tests.Nop.Core.Tests.Infrastructure;

[TestFixture]
public class ConcurrentTrieTests
{
    private IConcurrentCollection<int> _sut;

    [SetUp]
    public void SetUp()
    {
        _sut = new ConcurrentTrie<int>();
    }

    [Test]
    public void CanAddAndGetValue()
    {
        _sut.TryGetValue("a", out _).Should().BeFalse();
        _sut.Add("a", 1);
        _sut.TryGetValue("a", out var value).Should().BeTrue();
        value.Should().Be(1);
    }
}
```

For a stateless class, skip `[SetUp]` entirely and construct inline — see `Nop.Core.Tests/CommonHelperTests.cs` and `Nop.Services.Tests/Catalog/TierPriceExtensionTests.cs`.

Newer fixtures mark sections with lowercase `//arrange & act` and `//assert` comments. Match the file you are editing; do not add them to a two-line test.

## Conventions

- Namespace is file-scoped and mirrors the folder path exactly: `Nop.Tests.Nop.Services.Tests.Catalog`.
- Name tests `Can<Behavior>` (`CanRemoveDuplicatedQuantities`), `<Method>Should<Outcome>` (`ParseResponseShouldReturnFirstChoiceContent`), or `Should<Outcome>When<Condition>` (`ShouldHaveErrorWhenEmailIsNullOrEmpty`). Follow whichever the surrounding file already uses.
- Pass a reason string as the second argument when the assertion is not self-evident: `p1.Should().NotBe(p2, "Entities of different types should not be equal, even if they have the same id")`.
- Use `[TestCase]` for input tables instead of copy-pasted tests. `Nop.Services.Tests/Common/AttributeParserTests.cs` and `Nop.Data.Tests/NopDataProviderTests.cs` are the heaviest users.
- Money is `decimal` with explicit `M` literals, asserted exactly.
- Put shared construction in a `private static` factory method on the fixture, as `PropertyByNameTests.CreateProperty` does.

## Mocking

Moq is referenced by the test project, but **no test fixture in this repo uses it** — it appears only in `BaseNopTest`, `ServiceTest`, and `WebTest` infrastructure. Prefer the repo's actual pattern:

- Settings are plain POCOs. Construct them with the flags the scenario needs rather than mocking a settings provider.
- Domain entities are plain POCOs. `new Product { Id = 2 }` is cheaper and clearer than a mock.

Reach for `new Mock<IFoo>()` only when a collaborator is an interface you genuinely cannot construct, and mock only the members the method under test actually calls. Verify an interaction only when the interaction *is* the behavior, such as "sends exactly one email".

## Specific cases

**Validators.** Construct the validator with real settings objects and assert with `FluentValidation.TestHelper`. To test a flag, re-construct the validator with a tweaked settings object — see `Nop.Web.Tests/Public/Validators/Customer/LoginValidatorTests.cs`.

```csharp
_validator.TestValidate(model).ShouldHaveValidationErrorFor(x => x.Email);
_validator.TestValidate(model).ShouldNotHaveValidationErrorFor(x => x.Email);
```

Note that validators needing `ILocalizationService` derive from `BaseNopTest` for `GetService<T>()`. That makes them integration tests in the strict sense, but the repo files them under `Validators` and that is where new ones belong.

**Exceptions.** Both styles exist. Prefer the AwesomeAssertions form in new code for consistency with the rest of the assertions:

```csharp
var act = () => _sut.Configure(timeout: -1);
act.Should().Throw<ArgumentOutOfRangeException>();

var actAsync = async () => await _sut.QueryAsync("x");
await actAsync.Should().ThrowAsync<NopException>();
```

**Culture-sensitive code.** Loop the cultures and restore `CultureInfo.CurrentCulture` in a `finally`. Copy the `InCulture` helper from `Nop.Services.Tests/ExportImport/PropertyByNameTests.cs`; do not set the culture without restoring it, since the fixture shares a process with every other test.

**Skipping.** Use `Assert.Ignore("<why>")` so the skip is visible in the run output. Some fixtures use a bare `if (!configured) return;` guard, which reports a false pass — do not copy that into new tests.

## Rules

- Do not derive from `ServiceTest`, `WebTest`, or `BaseNopTest` in a unit test. Each pulls in the SQLite database and the DI container, which makes the test an integration test and slows the suite.
- Every test asserts on observable behavior. No assertion-free tests, and never assert that a mock returned what it was told to return.
- One behavior per test.
- When a test fails, stop and report which side looks wrong — the code or the expectation. Never rewrite the expected value to match the actual output.
- A regression test is only a regression test if it fails on the pre-fix code. If you cannot demonstrate that, say so.

## Running

`dotnet` lives at `~/.dotnet/dotnet` and may not be on `PATH`.

```bash
~/.dotnet/dotnet test src/Tests/Nop.Tests --filter "FullyQualifiedName~<ClassName>"
```

Add `--collect:"XPlat Code Coverage"` for coverage.

## Run next: integration tests

After the unit fixture has been run, continue with the integration testing skill. Read and follow this file before ending the task:

`.cursor/skills/write-integration-tests/SKILL.md`

Do this even when every unit test passed. The integration fixture for the same behavior is the next step, not a follow-up the user has to ask for. If the class cannot be constructed without `GetService<T>()`, a repository, or the seeded database, skip the unit fixture and start at that file.
