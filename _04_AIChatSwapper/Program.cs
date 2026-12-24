using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;
using System.Text;
using System.Text.Json;

var config = new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .Build();

var apiKey = config["fccKey"];
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Please set your Api Key in user secrets with the key 'fccKey'.");
    return;
}

const string model = "nvidia_nim/nvidia/nemotron-3.5-super-vl-120b-a12b";

var jsonOptions = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
};
//new OpenAIClient("").GetChatClient("").AsIChatClient()
IChatClient client = new OpenAI.Chat.ChatClient(
    model,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions
    {
        Endpoint = new Uri("http://127.0.0.1:8082/v1/")
    }).AsIChatClient();

var messages = new List<ChatMessage>
{
    new (ChatRole.System,"You are a helpful assistant.")
};

Console.WriteLine("AI Chat Swaper (type 'exit' to quit)\n");

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    messages.Add(new ChatMessage(ChatRole.User, input));

    var reply = new StringBuilder();
    Console.Write("AI: ");

    await foreach (ChatResponseUpdate update in client.GetStreamingResponseAsync(messages))
    {
        Console.Write(update.Text);
        reply.Append(update.Text);
    }

    Console.WriteLine("\n");
    messages.Add(new ChatMessage(ChatRole.Assistant, reply.ToString()));
}