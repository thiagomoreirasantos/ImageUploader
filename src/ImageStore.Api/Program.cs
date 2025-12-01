using ImageStore.Application;
using ImageStore.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AzureBlobStorageOptions>(builder.Configuration.GetSection("AzureBlobStorage"));

builder.Services.AddSingleton<IFileStorageService, AzureBlobStorageService>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

await app.RunAsync();
