using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using System.ClientModel;   
using OpenAI;
using System.Diagnostics;
using OpenAI.Responses;
using System.Text.Json;

IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string endpoint = config["endpoint"]!;
string apikey = config["apikey"]!;
string model = config["model"]!;

OpenAIClient client = new OpenAIClient(new ApiKeyCredential(apikey), new OpenAIClientOptions
{
    Endpoint = new Uri(endpoint + "/openai/v1/")
});

IChatClient chatClient = client.GetChatClient(model).AsIChatClient();

var publishVideo = new ApprovalRequiredAIFunction(AIFunctionFactory.Create(
    (string stockNumber, string channel) =>
    {
        var receipt = $"SIMULATED PUBLISH: stock {stockNumber} -> {channel}";
        Console.WriteLine($"[Tool executed] {receipt}");
        return receipt;
    },
    name: "publish_video",
    description: "Simulate publishing an inventory video using the specified stock number and channel."));

AIAgent agent = chatClient.AsHarnessAgent(new HarnessAgentOptions
{
    Name = "inventory-publishing-demo",
    DisableTodoProvider = true,
    DisableAgentModeProvider = true,
    DisableFileMemory = true,
    DisableAgentSkillsProvider = true,
    DisableWebSearch = true,
    ChatOptions = new ChatOptions
    {
        Instructions = """
            For each new publish request, call publish_video once.
            Pass stockNumber and channel exactly as written.
            Repeated publish requests are intentional in this simulation.
            After the tool succeeds or approval is denied, report the result and stop.
            """,
        Tools = [publishVideo]
    }
});

AgentSession session = await agent.CreateSessionAsync();

await RunTurnAsync("1. First request", "Publish stockNumber A123 to channel YouTube.");
await RunTurnAsync("2. Same arguments, same session", "Publish stockNumber A123 to channel YouTube again.");
await RunTurnAsync("3. Changed channel, same session", "Publish stockNumber A123 to channel LinkedIn.");

async Task RunTurnAsync(string title, string prompt)
{
    Console.WriteLine($"\n--- {title} ---");
    AgentResponse response = await agent.RunAsync(prompt, session);

    while (response.Messages.SelectMany(message => message.Contents)
        .OfType<ToolApprovalRequestContent>().FirstOrDefault() is { } request)
    {
        if (request.ToolCall is not FunctionCallContent call)
        {
            throw new InvalidOperationException("Expected a function call.");
        }

        Console.WriteLine($"[Approval requested] {call.Name} {JsonSerializer.Serialize(call.Arguments)}");

        string? choice;
        do
        {
            Console.Write("Approve [o]nce, approve [s]ame arguments for this session, or [d]eny? ");
            choice = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (choice is null)
            {
                throw new InvalidOperationException("Approval requires console input.");
            }
        }
        while (choice is not ("o" or "s" or "d"));

        AIContent decision = choice == "s"
            ? request.CreateAlwaysApproveToolWithArgumentsResponse()
            : request.CreateResponse(approved: choice == "o");

        response = await agent.RunAsync(new ChatMessage(ChatRole.User, [decision]), session);
    }

    Console.WriteLine(response.Text);
}
