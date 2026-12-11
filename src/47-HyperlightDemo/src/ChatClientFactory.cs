using System.ClientModel;
using System.ClientModel.Primitives;
using Azure.Identity;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

namespace HyperlightAgentDemo;

/// <summary>
/// Creates an Azure OpenAI chat client using the OpenAI SDK against the Azure
/// OpenAI v1 endpoint. Settings come from dotnet user-secrets:
///   endpoint - Azure OpenAI resource endpoint (required)
///   model    - model deployment name (required)
///   apikey   - API key (optional; falls back to DefaultAzureCredential)
/// </summary>
public static class ChatClientFactory
{
    public static (IChatClient Client, string Description) Create()
    {
        IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

        string endpoint = config["endpoint"]
            ?? throw new InvalidOperationException("Missing 'endpoint' in user-secrets. Run: dotnet user-secrets set endpoint <your-azure-openai-endpoint>");
        string model = config["model"]
            ?? throw new InvalidOperationException("Missing 'model' in user-secrets. Run: dotnet user-secrets set model <your-deployment-name>");
        string? apikey = config["apikey"];

        var options = new OpenAIClientOptions
        {
            Endpoint = new Uri(endpoint.TrimEnd('/') + "/openai/v1/")
        };

#pragma warning disable OPENAI001 // BearerTokenPolicy constructor is marked experimental
        OpenAIClient client = string.IsNullOrWhiteSpace(apikey)
            ? new OpenAIClient(new BearerTokenPolicy(new DefaultAzureCredential(), "https://ai.azure.com/.default"), options)
            : new OpenAIClient(new ApiKeyCredential(apikey), options);
#pragma warning restore OPENAI001

        return (client.GetChatClient(model).AsIChatClient(), $"Azure OpenAI ({model})");
    }
}
