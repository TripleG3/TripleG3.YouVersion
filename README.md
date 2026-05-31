# TripleG3.YouVersion

A strongly-typed .NET client package for YouVersion REST APIs with simple dependency injection setup.

## Features

- Strong request/response models for YouVersion endpoints.
- Enums and constants for predictable parameter selection.
- Async API methods returning strongly typed .NET models.
- `IServiceCollection` extensions for API key and `HttpClient` registration.

## Supported endpoints

- `GET /versions`
- `GET /verse_of_the_day/{day_of_year}`
- `GET /verse_of_the_day`
- `GET /bibles`
- `GET /bibles/{bible_id}`
- `GET /bibles/{bible_id}/books`
- `GET /bibles/{bible_id}/books/{book_usfm}`
- `GET /bibles/{bible_id}/books/{book_usfm}/chapters`
- `GET /bibles/{bible_id}/books/{book_usfm}/chapters/{chapter_number}/verses`
- `GET /highlights`

## Install

```bash
dotnet add package TripleG3.YouVersion
```

## Configure and use

```csharp
using Microsoft.Extensions.DependencyInjection;
using TripleG3.YouVersion.Abstractions;
using TripleG3.YouVersion.Extensions;
using TripleG3.YouVersion.Requests;

var services = new ServiceCollection();

services.AddYouVersionClient(options =>
{
    options.ApiKey = "YOUR_API_KEY";
    options.BaseAddress = "https://developers.youversionapi.com/1.0/";
    options.AcceptLanguage = "en";
});

using var provider = services.BuildServiceProvider();
var client = provider.GetRequiredService<IYouVersionClient>();

var versionResponse = await client.GetVersionsAsync();
var votd = await client.GetVerseOfDayAsync(1, new GetVerseOfDayRequest(VersionId: 1));
```

## Attribution

Provided by: **YouVersion**

- Website: https://www.youversion.com/
- API documentation: https://developers.youversion.com/api/data-exchange

All API content and rights belong to YouVersion.
