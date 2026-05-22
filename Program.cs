using LinkPreview.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient("LinkPreviewClient", client => {
    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
    client.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddScoped<ILinkPreviewService, LinkPreviewService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();



app.MapGet("/api/preview", async(string url, ILinkPreviewService previewService) =>
{
    var preview = await previewService.GetPreviewAsync(url);
    return preview is not null
        ? Results.Ok(preview)
        : Results.BadRequest("Could not fetch preview for the provided URL.");
});

app.Run();

