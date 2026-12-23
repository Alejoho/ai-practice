using Microsoft.Extensions.Configuration;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Text.Json;

var config = new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .Build();

var apiKey = config["fccKey"];
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Please set your NVIDIA_API_KEY in user secrets with the key 'apiKey'.");
    return;
}

const string model = "nvidia_nim/nvidia/nemotron-3.5-super-vl-120b-a12b";

var jsonOptions = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
};

var client = new ChatClient(
    model,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions
    {
        Endpoint = new Uri("http://127.0.0.1:8082/v1/")
    });

var messages = new List<ChatMessage>
{
    new SystemChatMessage("You are a helpful assistant.")
};

Console.WriteLine("Open AI Sdk Chat (type 'exit' to quit)\n");

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    messages.Add(new UserChatMessage(input));

    var completion = await client.CompleteChatAsync(messages);
    var reply = completion.Value.Content[0].Text;

    messages.Add(new AssistantChatMessage(reply));
    Console.WriteLine($"AI: {reply}\n");
}

//record ChatMessage(string Role, string Content);
//record ChatRequest(string Model, List<ChatMessage> Messages, int MaxTokens, double Temperature, bool Stream = false);
//record ChatResponse(List<Choice> Choices);
//record Choice(ChatMessage Message);

//record ChatStreamChunk(List<StreamChoice> Choices);
//record StreamChoice(Delta Delta);
//record Delta(string? Content);