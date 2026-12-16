using System.Text.Json;
using Azure.Storage.Blobs;

public interface IBlobQuantityService
{
    Task<QuantityAggregationResult> AggregateQuantitiesAsync(CancellationToken cancellationToken = default);
    Task<QuantityAggregationResult> AggregateQuantitiesAsync(DateOnly date, string? filename, CancellationToken cancellationToken = default);
}

public class BlobQuantityService(BlobServiceClient blobServiceClient) : IBlobQuantityService
{
    private string _containerName = "demo-1";

    private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };



    public async Task<QuantityAggregationResult> AggregateQuantitiesAsync(CancellationToken cancellationToken = default)
    {
        var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
        var result = new QuantityAggregationResult();

        await foreach (var blobItem in containerClient.GetBlobsAsync(cancellationToken: cancellationToken))
        {
            if (!blobItem.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                continue; // Skip non-JSON files
            }

            result.TotalFiles++;
            try
            {
                var blobClient = containerClient.GetBlobClient(blobItem.Name);
                var downloadResponse = await blobClient.DownloadContentAsync(cancellationToken);
                var content = downloadResponse.Value.Content.ToString();

                await using var downloadStream = await blobClient.OpenReadAsync(cancellationToken: cancellationToken);
                var records = await JsonSerializer.DeserializeAsync<List<BlobQuantityRecord>>(
                    downloadStream,
                    jsonOptions, cancellationToken);




                if (records == null || records.Count == 0)
                {
                    result.SkippedFiles++;
                    continue; // Skip empty files
                }

                result.FileResults.Add(new BlobQuantityResult
                {
                    FileName = blobItem.Name,
                    Quantity = records.Sum(r => r.Quantity)
                });

                result.TotalQuantity += records.Sum(r => r.Quantity);
                result.ProcessedFiles++;

            }
            catch (Exception ex)
            {
                // Log the error and continue processing other files
                Console.WriteLine($"Error processing blob {blobItem.Name}: {ex.Message}");
            }
            finally
            {
                result.SkippedFiles++;
            }
        }

        return result;
    }

    public async Task<QuantityAggregationResult> AggregateQuantitiesAsync(DateOnly date, string? fileName, CancellationToken cancellationToken = default)
    {
        var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
        var result = new QuantityAggregationResult();

        var blobsobj = containerClient.GetBlobs().Where(b => b.Name.StartsWith(fileName, StringComparison.OrdinalIgnoreCase));//.GetBlobsAsync(cancellationToken: cancellationToken);

        if (!blobsobj.Any())
        {
            return result; // Return empty result if no blobs match the filename filter
        }

        foreach (var blobItem in blobsobj)
        {
            if (!blobItem.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                continue; // Skip non-JSON files
            }

            result.TotalFiles++;
            try
            {
                var blobClient = containerClient.GetBlobClient(blobItem.Name);
                var downloadResponse = await blobClient.DownloadContentAsync(cancellationToken);
                var content = downloadResponse.Value.Content.ToString();

                await using var downloadStream = await blobClient.OpenReadAsync(cancellationToken: cancellationToken);
                var records = await JsonSerializer.DeserializeAsync<List<BlobQuantityRecord>>(
                    downloadStream,
                    jsonOptions, cancellationToken);

                if (records == null || records.Count == 0)
                {
                    result.SkippedFiles++;
                    continue; // Skip empty files
                }

                var filteredRecords = records.Where(r => r.TransactionDate.HasValue && r.TransactionDate.Value == date).ToList();

                if (filteredRecords.Count == 0)
                {
                    result.SkippedFiles++;
                    continue; // Skip files with no matching records
                }

                result.FileResults.Add(new BlobQuantityResult
                {
                    FileName = blobItem.Name,
                    Quantity = filteredRecords.Sum(r => r.Quantity)
                });

                result.TotalQuantity += filteredRecords.Sum(r => r.Quantity);
                result.ProcessedFiles++;

            }
            catch (Exception ex)
            {
                // Log the error and continue processing other files
                Console.WriteLine($"Error processing blob {blobItem.Name}: {ex.Message}");
            }
            finally
            {
                result.SkippedFiles++;
            }
        }

        return result;
    }
}