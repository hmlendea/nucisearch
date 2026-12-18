# Testing Strategy

NuciSearch uses NUnit for unit testing with Moq for mocking, and NUnit with FluentAssertions plus `Microsoft.AspNetCore.Mvc.Testing` for integration testing. The test suites cover the core search routing logic, geolocation, localisation, the HTTP pipeline, and edge cases.

## 1. Test Project Structure

```
NuciSearch/
├── NuciSearch.UnitTests/
│   ├── NuciSearch.UnitTests.csproj
│   └── Services/
│       └── SearchServiceTests.cs
└── NuciSearch.IntegrationTests/
    ├── NuciSearch.IntegrationTests.csproj
    ├── NuciSearchTestFactory.cs
    ├── TestDoubles.cs
    ├── OpenSearchDescriptionTests.cs
    ├── HomePageTests.cs
    ├── SearchServiceIntegrationTests.cs
    ├── RealGeolocationServiceTests.cs
    └── ServiceCompositionTests.cs
```

### Dependencies

```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.12.0" />
<PackageReference Include="NUnit" Version="5.0.0" />
<PackageReference Include="NUnit3TestAdapter" Version="6.3.1" />
<PackageReference Include="Moq" Version="4.21.0" />
<PackageReference Include="NuciLog.Core" Version="3.1.1" />
<PackageReference Include="NuciText.Obfuscation" Version="1.1.2" />
```

The integration-test project additionally depends on `FluentAssertions` (8.11.0) and `Microsoft.AspNetCore.Mvc.Testing` (10.0.16).

## 2. Test Organisation

### SearchServiceTests.cs

The single test file contains **192 tests** organised into logical sections:

| Section | Test Count | Coverage |
|---------|------------|----------|
| Empty / whitespace | 2 | Empty query handling |
| Search types | 7 | `images`, `maps`, `torrents`, `videos`, `text`, `auto` single-word |
| Image keywords | 18 | All image intent keywords |
| WikiData | 4 | Wikidata ID and keyword routing |
| Jira | 5 | Jira issue key patterns |
| Rally | 4 | Rally issue key patterns |
| Currency conversion | 10 | Various currency formats and normalisations |
| IP address | 6 | IP query patterns |
| Keyword redirects | ~80 | All provider keywords |
| Domain blacklists | ~25 | Game/topic domain exclusions |
| Deobfuscation | 4 | NuciText.Obfuscation integration |
| Query normalisation | 3 | Whitespace, zero-width chars |
| Text search fallback | 1 | Multi-word no-keyword fallback |

### Test Naming Convention

```
Given[Precondition]_When[Action]_Then[ExpectedOutcome]
```

Examples:
- `GivenEmptyQuery_WhenGettingSearchUrl_ThenReturnsEmptyString`
- `GivenImagesSearchType_WhenGettingSearchUrl_ThenReturnsDuckDuckGoImagesUrl`
- `GivenCurrencyQueryWithLei_WhenGettingSearchUrl_ThenNormalisesLeiToRon`

## 3. Test Setup

```csharp
[SetUp]
public void SetUp()
{
    Mock<ILogger> loggerMock = new();
    searchService = new SearchService(loggerMock.Object);
}
```

- **Logger mocking:** `ILogger` is mocked to verify logging calls
- **No DI container:** Tests instantiate `SearchService` directly
- **Culture control:** `[SetUICulture("ro-RO")]` and `[SetUICulture("en-GB")]` attributes set `CultureInfo.CurrentUICulture` for culture-aware tests

## 4. Key Test Patterns

### 4.1 Search Type Tests

```csharp
[Test]
public void GivenImagesSearchType_WhenGettingSearchUrl_ThenReturnsDuckDuckGoImagesUrl()
    => Assert.That(
        searchService.GetSearchUrl("cats", "images"),
        Is.EqualTo("https://duckduckgo.com/?iax=images&ia=images&q=cats"));

[Test]
[SetUICulture("ro-RO")]
public void GivenMapsSearchType_WhenGettingSearchUrl_ThenReturnsGoogleRoMapsUrl()
    => Assert.That(
        searchService.GetSearchUrl("london", "maps"),
        Is.EqualTo("https://google.ro/maps/search/london"));
```

### 4.2 Pattern Matching Tests

```csharp
[Test]
public void GivenJiraAapQuery_WhenGettingSearchUrl_ThenReturnsJiraUrl()
    => Assert.That(
        searchService.GetSearchUrl("AAP-123", "auto"),
        Is.EqualTo("https://worldpay.atlassian.net/browse/AAP-123"));

[Test]
public void GivenLowercaseJiraQuery_WhenGettingSearchUrl_ThenReturnsJiraUrlUppercased()
    => Assert.That(
        searchService.GetSearchUrl("aap-123", "auto"),
        Is.EqualTo("https://worldpay.atlassian.net/browse/AAP-123"));
```

### 4.3 Currency Normalisation Tests

```csharp
[Test]
public void GivenCurrencyQueryWithLei_WhenGettingSearchUrl_ThenNormalisesLeiToRon()
    => Assert.That(
        searchService.GetSearchUrl("100 lei in euro", "auto"),
        Is.EqualTo("https://duckduckgo.com/?q=100%20RON%20in%20EUR"));

[Test]
public void GivenCurrencyQueryWithRomanianInPreposition_WhenGettingSearchUrl_ThenNormalisesIn()
    => Assert.That(
        searchService.GetSearchUrl("100 RON \u00een EUR", "auto"),
        Is.EqualTo("https://duckduckgo.com/?q=100%20RON%20in%20EUR"));
```

### 4.4 Keyword Redirect Tests

```csharp
[Test]
public void GivenEmagKeyword_WhenGettingSearchUrl_ThenReturnsEmagUrl()
    => Assert.That(
        searchService.GetSearchUrl("emag laptop", "auto"),
        Is.EqualTo("https://emag.ro/search/laptop"));

[Test]
[SetUICulture("ro-RO")]
public void GivenIkeaKeyword_WhenGettingSearchUrl_ThenReturnsIkeaRoUrl()
    => Assert.That(
        searchService.GetSearchUrl("ikea scaun", "auto"),
        Is.EqualTo("https://ikea.com/ro/ro/search/?q=scaun"));
```

### 4.5 Domain Blacklist Tests

```csharp
[Test]
public void GivenMinecraftQuery_WhenGettingTextSearchUrl_ThenIncludesFandomBlacklist()
    => Assert.That(
        searchService.GetSearchUrl("minecraft building", "text"),
        Does.Contain("fandom"));

[Test]
public void GivenGtaQuery_WhenGettingTextSearchUrl_ThenIncludesRequestedDomainBlacklists()
    => Assert.That(
        searchService.GetSearchUrl("gta mission guide", "text"),
        Does.Contain("grandtheftwiki.com")
            .And.Contain("gta.fandom.com")
            .And.Contain("wikigta.org")
            .And.Contain("gtastarsandstripes.miraheze.org")
            .And.Contain("neoseeker.com")
            .And.Contain("rockstargames.fandom.com")
            .And.Contain("gtaboom.com")
            .And.Contain("sportskeeda.com")
            .And.Contain("gta5wiki.com"));
```

### 4.6 Deobfuscation Tests

```csharp
[Test]
public void GivenObfuscatedQuery_WhenGettingSearchUrl_ThenDeobfuscatesBeforeSearching()
{
    INuciTextObfuscator obfuscator = new NuciTextObfuscator(123456789);
    NuciTextObfuscatorOptions options = new() { UseApproximateReplacements = true };
    string obfuscatedQuery = obfuscator.Obfuscate("cats", options);

    string result = searchService.GetSearchUrl(obfuscatedQuery, "auto");

    Assert.That(
        result,
        Does.StartWith("https://search.brave.com/search?q=")
            .Or.StartWith("https://duckduckgo.com/?q="));
}
```

### 4.7 Query Normalisation Tests

```csharp
[Test]
public void GivenQueryWithZeroWidthCharacters_WhenGettingSearchUrl_ThenStripsZeroWidthCharacters()
{
    string result1 = searchService.GetSearchUrl("emag\u200B laptop", "auto");
    string result2 = searchService.GetSearchUrl("emag laptop", "auto");

    Assert.That(result1, Is.EqualTo(result2));
}
```

## 5. Running Tests

### Command Line

```bash
# Run all tests
dotnet test NuciSearch.UnitTests/NuciSearch.UnitTests.csproj
dotnet test NuciSearch.IntegrationTests/NuciSearch.IntegrationTests.csproj

# Run with coverage
dotnet test NuciSearch.UnitTests/NuciSearch.UnitTests.csproj --collect:"XPlat Code Coverage"

# Run specific test
dotnet test NuciSearch.UnitTests/NuciSearch.UnitTests.csproj --filter "FullyQualifiedName~GivenEmagKeyword"

# Run tests for specific culture
dotnet test NuciSearch.UnitTests/NuciSearch.UnitTests.csproj --filter "FullyQualifiedName~ro-RO"
```

### Test Output

```
Test Run Successful.
Total tests: 192
     Passed: 192
     Failed: 0
     Skipped: 0
```

## 6. Coverage Areas

### Covered

| Area | Coverage |
|------|----------|
| SearchService.GetSearchUrl | 100% of public API |
| End-to-end HTTP behaviour | `/`, `/opensearch.xml`, static assets, `/not-found`, `/Error` (integration tests) |
| IP-based localisation | `IpCultureProvider` via `X-Forwarded-For` and stubbed `IGeolocationService` (integration tests) |
| Real geolocation pipeline | Private/loopback/public IPv4 + IPv6 documentation ranges, caching, HTTP failure fallbacks (integration tests) |
| Service composition | Singleton lifetimes and concrete types resolved from the production DI container (integration tests) |
| All search types | All 6 types tested |
| All pattern matching | Jira, Rally, Wikidata, Currency, IP, Image keywords |
| All provider keywords | ~50 providers tested |
| Domain blacklists | All 12 blacklist patterns tested |
| Culture-aware URLs | Maps, Firefox, IKEA, Wikipedia |
| Deobfuscation | Integration with NuciText.Obfuscation |
| Query normalisation | Whitespace, zero-width, FormKC |
| Logging | Verified via mock |

### Integration Tests

`NuciSearch.IntegrationTests` (137 tests) hosts the application with `WebApplicationFactory<App>` (the production `Program` is static, so the test host targets the Blazor `App` component assembly). `NuciSearchTestFactory` replaces `ILogger` with an in-memory `RecordingLogger`, stubs `IGeolocationService`, and routes the named `"Geolocation"` `HttpClient` through a stub `HttpMessageHandler`, so tests are deterministic with no network access. Test fixtures:

| Fixture | Coverage |
|---------|----------|
| `OpenSearchDescriptionTests` | `/opensearch.xml` status/content type/body contract, repeat requests, non-GET verbs, localisation cases |
| `HomePageTests` | `/` shell/head contract, `?q=` variants, static assets, `/not-found` and unknown routes |
| `SearchServiceIntegrationTests` | Production `ISearchService` from DI: routing, empty/blank/null queries, search-type case-insensitivity, culture-aware URLs, blacklists, logging |
| `RealGeolocationServiceTests` | Real `GeolocationService`: private/loopback/unparseable IPs, public IPv4/IPv6, response mapping, caching, HTTP 500 and malformed JSON fallbacks |
| `ServiceCompositionTests` | DI container lifetimes, Microsoft logging/memory-cache/http-client registrations, `HttpPipelineTests`: static assets, no-redirect behaviour, `/Error` |

Note: `Home.razor` renders with `prerender: false`, so the initial `/` response contains only the application shell (head, Blazor bootstrap, silent reconnection host); component markup renders over the Blazor circuit. `/opensearch.xml` is served from `wwwroot` as `text/xml` when the static-assets middleware runs before the minimal API endpoint.

### Not Covered (by design)

| Area | Reason |
|------|--------|
| Blazor Components (interactive) | UI tests require browser automation (Playwright) |
| Interactive search submission | Requires a live Blazor circuit; covered at the service level by `SearchServiceIntegrationTests` |


## 7. Adding New Tests

### For New Provider Keywords

```csharp
[Test]
public void GivenNewProviderKeyword_WhenGettingSearchUrl_ThenReturnsNewProviderUrl()
    => Assert.That(
        searchService.GetSearchUrl("newprovider query", "auto"),
        Is.EqualTo("https://newprovider.com/search?q=query"));
```

### For New Pattern Matching

```csharp
[Test]
public void GivenNewPattern_WhenGettingSearchUrl_ThenRoutesCorrectly()
    => Assert.That(
        searchService.GetSearchUrl("PATTERN-123", "auto"),
        Is.EqualTo("https://expected.url/PATTERN-123"));
```

### For New Domain Blacklist

```csharp
[Test]
public void GivenNewGameQuery_WhenGettingTextSearchUrl_ThenIncludesNewBlacklist()
    => Assert.That(
        searchService.GetSearchUrl("newgame guide", "text"),
        Does.Contain("newgame.fandom.com"));
```

### For Culture-Aware Behaviour

```csharp
[Test]
[SetUICulture("de-DE")]
public void GivenMapsSearchType_WhenGettingSearchUrl_ThenReturnsGermanMapsUrl()
    => Assert.That(
        searchService.GetSearchUrl("berlin", "maps"),
        Is.EqualTo("https://google.de/maps/search/berlin"));
```

## 8. Test Data

### Test Values

| Category | Values Used |
|----------|-------------|
| Queries | `"cats"`, `"emag laptop"`, `"AAP-123"`, `"Q42"`, `"100 USD in EUR"` |
| IPs | `"127.0.0.1"`, `"::1"`, `"192.168.1.1"`, `"8.8.8.8"` |
| Cultures | `"en-GB"`, `"ro-RO"` |
| Search types | `"auto"`, `"text"`, `"images"`, `"maps"`, `"torrents"`, `"videos"` |

### Obfuscation Test Data

```csharp
INuciTextObfuscator obfuscator = new NuciTextObfuscator(123456789);
NuciTextObfuscatorOptions options = new() { UseApproximateReplacements = true };
string obfuscatedQuery = obfuscator.Obfuscate("cats", options);
```

The seed `123456789` ensures deterministic obfuscation for reproducible tests.

## 9. CI/CD Integration

### GitHub Actions (dotnet.yml)

The `.github/workflows/dotnet.yml` workflow runs on pushes and pull requests targeting `master`. It tests both Linux (`ubuntu-latest`) and Windows (`windows-latest`) with .NET 10, restoring dependencies, building the solution, and running the tests.

Dependabot is configured in `.github/dependabot.yml` to open weekly NuGet update pull requests. Test dependencies are grouped; the `.NET` workflow validates each pull request.

### Test Results

- Tests run on every push and PR
- Must pass for merge
- Coverage reported via Codecov (if configured)

## 10. Debugging Failed Tests

### Common Failure Patterns

| Failure | Likely Cause |
|---------|--------------|
| `Expected: "https://emag.ro/search/laptop"` but was `"https://emag.ro/search/laptop%20"` | Trailing space in query not trimmed |
| `Expected: "https://google.ro/maps/search/london"` but was `"https://google.co.uk/maps/search/london"` | Culture not set correctly |
| `Expected: "https://duckduckgo.com/?q=100%20RON%20in%20EUR"` but was `"https://duckduckgo.com/?q=100%20lei%20in%20EUR"` | Currency normalisation not applied |
| `Does.Contain("fandom")` failed | Blacklist pattern not matching |

### Debugging Tips

1. **Run single test with verbose output:**
   ```bash
   dotnet test --filter "FullyQualifiedName=GivenEmagKeyword" --logger "console;verbosity=detailed"
   ```

2. **Add temporary logging to SearchService:**
   ```csharp
   logger.Info(NuciSearchOperation.Search, OperationStatus.Started,
       [new(NuciSearchLogInfoKey.Query, query)]);
   ```

3. **Check regex patterns** in `SearchService.cs` static fields

4. **Verify culture** with `[SetUICulture]` attribute on test method