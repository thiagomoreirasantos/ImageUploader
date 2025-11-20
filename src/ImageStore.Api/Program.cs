using ImageStore.Application;
using ImageStore.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Configuration
builder.Services.Configure<AzureBlobStorageOptions>(builder.Configuration.GetSection("AzureBlobStorage"));

// Register storage service
builder.Services.AddSingleton<IFileStorageService, AzureBlobStorageService>();

// Add controllers if needed later
builder.Services.AddControllers();

// Add OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

await app.RunAsync();
