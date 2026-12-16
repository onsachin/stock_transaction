using Azure.Core;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.Storage.Blobs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var credential = AzureCredentialFactory.Create(builder.Environment);
builder.Services.AddScoped<IBlobQuantityService, BlobQuantityService>();

builder.Services.AddSingleton(_ =>
{
    return new BlobServiceClient(
        new Uri($"https://{Config.AccountName}.blob.core.windows.net"),
        credential);
});

builder.Services.AddSingleton(serviceProvider =>
    serviceProvider.GetRequiredService<BlobServiceClient>().GetBlobContainerClient(Config.ContainerName));


var app = builder.Build();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

//app.UseHttpsRedirection();


app.MapGet("/blobs", async (BlobContainerClient container, CancellationToken cancellationToken) =>
{
    var blobs = new List<object>();

    await foreach (var blob in container.GetBlobsAsync(cancellationToken: cancellationToken))
    {   
        blobs.Add(new { blob.Name, blob.Properties.ContentLength , blob.Properties.LastModified});
    }

    return Results.Ok(blobs);
})
.WithName("GetStorage");


app.MapGet("/quantity", async (IBlobQuantityService blobQuantityService, CancellationToken cancellationToken) =>
{
    var result = await blobQuantityService.AggregateQuantitiesAsync(cancellationToken);
    return Results.Ok(result);
})
.WithName("GetQuantity");


app.MapGet("/quantitybydate", async (IBlobQuantityService blobQuantityService, DateOnly date, string fileName, CancellationToken cancellationToken) =>
{
    if (date == default(DateOnly))
    {
        return Results.BadRequest("Date parameter is required.");
    }

    var result = await blobQuantityService.AggregateQuantitiesAsync(date, fileName, cancellationToken);
    int totalQty = result.FileResults.Sum(r => r?.Quantity ?? 0);
    return Results.Ok(new { TotalQuantity = totalQty });
})
.WithName("QuantityByDate");

app.MapGet("/account", async (BlobContainerClient container, CancellationToken cancellationToken) =>
{
    var armclient = new ArmClient(
        credential);
var subscription = await armclient.GetDefaultSubscriptionAsync(cancellationToken);
    return Results.Ok(subscription.Data.SubscriptionId);
})
.WithName("GetAccount");

app.Run();

