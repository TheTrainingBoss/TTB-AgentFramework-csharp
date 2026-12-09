using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using System.ClientModel;   
using OpenAI;
using OpenAI.Chat;
using System.Diagnostics;
using OpenAI.Responses;

IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string endpoint = config["endpoint"]!;
string apikey = config["apikey"]!;
string model = config["model"]!;

OpenAIClient client = new OpenAIClient(new ApiKeyCredential(apikey), new OpenAIClientOptions
{
    Endpoint = new Uri(endpoint + "/openai/v1/")
});

IChatClient chatClient = client
    .GetChatClient(model)
    .AsIChatClient();

var inventoryTool = AIFunctionFactory.Create(
    () => "Stock A123: 2027 Cadillac Lyriq, 8 photos, interior photo missing.",
    name: "get_inventory_snapshot",
    description: "Retrieve the current demo inventory and photo status.");

AIAgent agent = chatClient.AsHarnessAgent(new HarnessAgentOptions
{
    Name = "inventory-video-planner",
    DisableWebSearch = true,
    DisableFileMemory = true,
    ChatOptions = new ChatOptions
    {
        Instructions = """
            Use the inventory tool before drafting a vehicle video plan.
            Flag missing assets and base the plan on the available photos.
            """,
        Tools = [inventoryTool]
    }
});

AgentSession session = await agent.CreateSessionAsync();

var plan = await agent.RunAsync(
    "Draft a plan for a 15-second inventory video.", session);
Console.WriteLine(plan.Text);
Console.WriteLine("===================================");


var revision = await agent.RunAsync(
    "Revise the plan so the video can be made with the photos we have.", session);
Console.WriteLine(revision.Text);