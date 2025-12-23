# AWS S3 Presigned URLs Demo for .NET

This sample demonstrates how to generate AWS S3 presigned URLs with ASP.NET Core for secure, time-limited file uploads and downloads. Includes a Blazor WebAssembly frontend for direct browser uploads.

## Article

Full article: [AWS S3 Presigned URLs for .NET – Secure File Uploads & Downloads](https://codewithmukesh.com/blog/aws-s3-presigned-urls-dotnet/)

## Prerequisites

- .NET 10 SDK
- AWS Account with S3 access
- AWS CLI configured with credentials
- An existing S3 bucket

## Project Structure

```
PresignedUrlDemo.slnx              # Solution file (new slnx format)
PresignedUrlDemo.Api/              # Backend API
├── Program.cs                     # Main application with all endpoints
├── appsettings.json               # Base configuration with AWS region
├── appsettings.Development.json   # Local development settings
└── Properties/launchSettings.json # Launch profiles
PresignedUrlDemo.Blazor/           # Blazor WASM frontend
├── Program.cs                     # Entry point with HttpClient config
├── Pages/Home.razor               # Upload component
├── Layout/MainLayout.razor        # Layout
└── wwwroot/index.html             # HTML host
```

## Running the Application

### Start the API (Terminal 1)

```bash
cd PresignedUrlDemo.Api
dotnet run
```

API available at: `http://localhost:5268/scalar/v1`

### Start the Blazor App (Terminal 2)

```bash
cd PresignedUrlDemo.Blazor
dotnet run
```

Blazor app available at: `http://localhost:5269`

## API Endpoints

| Endpoint | Description |
|----------|-------------|
| `GET /download-url` | Generate presigned URL for downloading a file |
| `GET /upload-url` | Generate presigned URL for uploading a file |
| `GET /upload-url-typed` | Generate presigned URL with content-type restriction |
| `GET /user-upload-url` | Generate user-specific upload URL (secure pattern) |
| `GET /list-objects` | List objects in a bucket |
| `GET /delete-url` | Generate presigned URL for deleting a file |
| `GET /health` | Health check endpoint |
| `GET /openapi/v1.json` | OpenAPI specification |
| `GET /scalar/v1` | Scalar API Reference UI |

## Example Usage

### Generate Download URL

```
GET /download-url?bucket=my-bucket&key=documents/report.pdf&expiresInMinutes=60
```

### Generate Upload URL

```
GET /upload-url?bucket=my-bucket&key=uploads/image.png&expiresInMinutes=15
```

### Upload File Using Presigned URL (C#)

```csharp
// Step 1: Get presigned URL from API
var response = await httpClient.GetFromJsonAsync<PresignedUrlResponse>(
    "/upload-url?bucket=my-bucket&key=test.txt&expiresInMinutes=15");

// Step 2: Upload directly to S3
using var content = new StreamContent(fileStream);
using var s3Client = new HttpClient();
await s3Client.PutAsync(response.Url, content);
```

## S3 Bucket CORS Configuration

For browser uploads, add CORS configuration to your bucket:

```json
[
    {
        "AllowedHeaders": ["*"],
        "AllowedMethods": ["PUT", "GET"],
        "AllowedOrigins": ["http://localhost:5269", "https://yourdomain.com"],
        "ExposeHeaders": ["ETag"],
        "MaxAgeSeconds": 3000
    }
]
```

## NuGet Packages

### API Project
- `AWSSDK.S3` - AWS S3 SDK
- `AWSSDK.Extensions.NETCore.Setup` - AWS DI integration
- `Microsoft.AspNetCore.OpenApi` - Built-in OpenAPI support (.NET 10)
- `Scalar.AspNetCore` - Modern API documentation UI

### Blazor Project
- `Microsoft.AspNetCore.Components.WebAssembly` - Blazor WASM runtime

## License

MIT
