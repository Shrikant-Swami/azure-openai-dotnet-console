using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

Console.WriteLine("Hello, World!");

// Load config from appsettings.json
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var endpoint = config["AzureOpenAI:Endpoint"];
var apiKey = config["AzureOpenAI:ApiKey"];
var modelName = config["AzureOpenAI:DeploymentName"];

if (string.IsNullOrEmpty(endpoint) ||
    string.IsNullOrEmpty(apiKey) ||
    string.IsNullOrEmpty(modelName))
{
    Console.WriteLine("Azure OpenAI configuration missing.");
    return;
}

// Create Azure OpenAI client
var client = new AzureOpenAIClient(
    new Uri(endpoint),
    new AzureKeyCredential(apiKey));

var chatClient = client.GetChatClient(modelName);

// System prompt
var messages = new List<ChatMessage>
{
    new SystemChatMessage(
        "You are a helpful .NET developer assistant. Keep answers concise.")
};

Console.WriteLine("AI Assistant ready!");
Console.WriteLine("Type your question or 'exit' to quit.\n");

while (true)
{
    Console.Write("You: ");
    var userInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userInput) ||
        userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    messages.Add(new UserChatMessage(userInput));

    Console.Write("AI: ");

    var result = await chatClient.CompleteChatAsync(messages);

    var response = result.Value.Content[0].Text;

    Console.WriteLine(response);
    Console.WriteLine();

    // Maintain conversation history
    messages.Add(new AssistantChatMessage(response));
}