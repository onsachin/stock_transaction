using Azure.Core;
using Azure.Identity;

public class AzureCredentialFactory
{
    [Obsolete]
    public static TokenCredential Create(IWebHostEnvironment env)
    {
        if(env.IsDevelopment())
        {
            return new AzureCliCredential();
        }

        var clientId = "46b86bf2-1196-4fd6-86fe-61e26a43f2aa";
        if(string.IsNullOrEmpty(clientId))
        {
            throw new InvalidOperationException("AZURE_CLIENT_ID environment variable is not set.");
        }
       
        return new ManagedIdentityCredential(clientId: clientId);
    }
}