# LinkPreview

Small ASP.NET Core minimal API that fetches basic link preview metadata (title, description, image, site name) from a target URL.

## Features
- Single endpoint: GET /api/preview?url={url}
- Extracts Open Graph, Twitter and standard metadata when available
- Resolves relative image URLs against the requested URL
- Uses a named HttpClient with a short timeout and custom User-Agent

## Endpoint

GET /api/preview

Query parameters:
- url (required) - absolute URL to fetch metadata for

Example request:

curl -G "http://localhost:5013/api/preview" --data-urlencode "url=https://example.com"

Example curl:

```bash
curl -s "http://localhost:8000/api/preview?url=https://example.com"
```


Example successful response (200):

{
  "title": "Example Domain",
  "description": "This domain is for use in illustrative examples in documents.",
  "imageUrl": "https://example.com/og-image.png",
  "siteName": "Example"
}

If the service cannot fetch or parse the preview, it returns 400 with a short error message.

## How it works

- LinkPreviewService uses HtmlAgilityPack to parse returned HTML and looks for meta tags in this order: Open Graph (og:*), Twitter (twitter:*), then fallback tags like `<title>` and `description`.
- The IHttpClientFactory is configured in Program.cs with a named client `LinkPreviewClient` that sets a User-Agent and a 5-second timeout.

## Development

Prerequisites:
- .NET 10 SDK

Run locally (from project root):

dotnet run --project LinkPreview.csproj

By default the launch settings expose http://localhost:5013 and https://localhost:7112.

You can also open the solution in Visual Studio and run the project.

## Files of interest

- Program.cs - minimal API wiring, DI and HttpClient configuration
- Services/LinkPreviewService.cs - metadata extraction logic
- Dtos/LinkPreviewDto.cs - response DTO
- LinkPreview.http - example HTTP request for use with REST clients (VSCode REST Client / similar)

## Dependencies
- HtmlAgilityPack

## Limitations & Notes
- The service performs a simple scrape without executing JavaScript; sites that render metadata only via JS will not work.
- The service swallows errors and returns 400 for failures — consider expanding error handling and logging for production use.
