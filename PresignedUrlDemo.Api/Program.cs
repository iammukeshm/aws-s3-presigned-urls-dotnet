using Amazon.S3;
using Amazon.S3.Model;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Register AWS S3 service
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonS3>();

// Add CORS for Blazor WASM client
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5269", "https://localhost:7138")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCors();

app.MapOpenApi();
app.MapScalarApiReference();

// ============================================
// ENDPOINT 1: Generate presigned URL for downloading
// ============================================
app.MapGet("/download-url", (string bucket, string key, int expiresInMinutes, IAmazonS3 s3) =>
{
    var request = new GetPreSignedUrlRequest
    {
        BucketName = bucket,
        Key = key,
        Verb = HttpVerb.GET,
        Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes)
    };

    var url = s3.GetPreSignedURL(request);

    return Results.Ok(new
    {
        Url = url,
        ExpiresAt = request.Expires,
        Bucket = bucket,
        Key = key,
        Method = "GET"
    });
})
.WithName("GetDownloadUrl")
.WithTags("Downloads");

// ============================================
// ENDPOINT 2: Generate presigned URL for uploading
// ============================================
app.MapGet("/upload-url", (string bucket, string key, int expiresInMinutes, IAmazonS3 s3) =>
{
    var request = new GetPreSignedUrlRequest
    {
        BucketName = bucket,
        Key = key,
        Verb = HttpVerb.PUT,
        Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes)
    };

    var url = s3.GetPreSignedURL(request);

    return Results.Ok(new
    {
        Url = url,
        ExpiresAt = request.Expires,
        Bucket = bucket,
        Key = key,
        Method = "PUT"
    });
})
.WithName("GetUploadUrl")
.WithTags("Uploads");

// ============================================
// ENDPOINT 3: Generate presigned URL with content type restriction
// ============================================
app.MapGet("/upload-url-typed", (string bucket, string key, string contentType, int expiresInMinutes, IAmazonS3 s3) =>
{
    var request = new GetPreSignedUrlRequest
    {
        BucketName = bucket,
        Key = key,
        Verb = HttpVerb.PUT,
        Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes),
        ContentType = contentType
    };

    var url = s3.GetPreSignedURL(request);

    return Results.Ok(new
    {
        Url = url,
        ExpiresAt = request.Expires,
        Bucket = bucket,
        Key = key,
        ContentType = contentType,
        Method = "PUT"
    });
})
.WithName("GetUploadUrlWithContentType")
.WithTags("Uploads");

// ============================================
// ENDPOINT 4: Generate user-specific upload URL (secure pattern)
// ============================================
app.MapGet("/user-upload-url", (string filename, string bucket, int expiresInMinutes, IAmazonS3 s3, HttpContext context) =>
{
    // In production, get userId from authentication claims
    var userId = context.User.FindFirst("sub")?.Value ?? "anonymous";

    // Generate a unique key with user isolation
    var key = $"user-uploads/{userId}/{Guid.NewGuid()}/{filename}";

    var request = new GetPreSignedUrlRequest
    {
        BucketName = bucket,
        Key = key,
        Verb = HttpVerb.PUT,
        Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes)
    };

    var url = s3.GetPreSignedURL(request);

    return Results.Ok(new
    {
        Url = url,
        ExpiresAt = request.Expires,
        Key = key,
        Method = "PUT"
    });
})
.WithName("GetUserUploadUrl")
.WithTags("Uploads");

// ============================================
// ENDPOINT 5: List objects in a bucket
// ============================================
app.MapGet("/list-objects", async (string bucket, string? prefix, IAmazonS3 s3) =>
{
    var request = new ListObjectsV2Request
    {
        BucketName = bucket,
        Prefix = prefix
    };

    var response = await s3.ListObjectsV2Async(request);

    var objects = response.S3Objects.Select(obj => new
    {
        Key = obj.Key,
        Size = obj.Size,
        LastModified = obj.LastModified
    });

    return Results.Ok(objects);
})
.WithName("ListObjects")
.WithTags("Objects");

// ============================================
// ENDPOINT 6: Generate presigned URL for deletion
// ============================================
app.MapGet("/delete-url", (string bucket, string key, int expiresInMinutes, IAmazonS3 s3) =>
{
    var request = new GetPreSignedUrlRequest
    {
        BucketName = bucket,
        Key = key,
        Verb = HttpVerb.DELETE,
        Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes)
    };

    var url = s3.GetPreSignedURL(request);

    return Results.Ok(new
    {
        Url = url,
        ExpiresAt = request.Expires,
        Bucket = bucket,
        Key = key,
        Method = "DELETE"
    });
})
.WithName("GetDeleteUrl")
.WithTags("Deletes");

// ============================================
// ENDPOINT 7: Health check
// ============================================
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy",
    Timestamp = DateTime.UtcNow
}))
.WithName("HealthCheck")
.WithTags("Health");

app.Run();
