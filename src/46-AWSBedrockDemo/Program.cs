using System.ClientModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;

IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string apikey = config["AWS_BEARER_TOKEN_BEDROCK"]!;

OpenAIClient client = new OpenAIClient(new ApiKeyCredential(apikey), new OpenAIClientOptions
{
    Endpoint = new Uri("https://bedrock-runtime.us-east-1.amazonaws.com/openai/v1")
});

IChatClient chatClient = client.GetChatClient("openai.gpt-oss-20b-1:0").AsIChatClient();

AIAgent agent = chatClient.AsAIAgent(
    name: "BedrockAssistant",
    instructions: "You are a helpful assistant. Keep answers brief.");

AgentSession session = await agent.CreateSessionAsync();

Console.WriteLine((await agent.RunAsync("My name is Lino. Say hello.", session)).Text);
Console.WriteLine((await agent.RunAsync("What is my name?", session)).Text);