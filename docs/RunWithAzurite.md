# Run API with Azurite (local Azure Blob Storage)

Prerequisites:
- .NET 10 SDK installed
- Azurite installed (npm i -g azurite) or use Docker image `mcr.microsoft.com/azure-storage/azurite`

Start Azurite (npm):

```bash
azurite --silent --location ./azurite --debug ./azurite/debug.log
```

Or use Docker:

```bash
docker run -p 10000:10000 -v "${PWD}/azurite:/data" mcr.microsoft.com/azure-storage/azurite
```

Configuration:
- `appsettings.json` currently uses `UseDevelopmentStorage=true`. Azurite supports the standard development storage connection string.

Run API:

```bash
cd src/ImageStore.Api
dotnet run
```

Test upload (curl):

```bash
curl -v -X POST "http://localhost:5240/api/uploads" -F "file=@/path/to/picture.jpg" -H "Accept: application/json"
```

Notes:
- If you run Azurite on non-default ports, update the connection string accordingly in `appsettings.json`.
- For CI: spin up Azurite container during pipeline and set `AzureBlobStorage:ConnectionString` to the development connection string or Azurite endpoint.
