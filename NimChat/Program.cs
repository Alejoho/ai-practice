using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

var config = new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .Build();

var apiKey = config["apiKey"];
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Please set your NVIDIA_API_KEY in user secrets with the key 'apiKey'.");
    return;
}

const string model = "nvidia/nemotron-3-ultra-550b-a55b";

var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

using var http = new HttpClient { BaseAddress = new Uri("https://integrate.api.nvidia.com/v1/") };
http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

var history = new List<ChatMessage> { new("system", "You are a helpful assistant.") };

Console.WriteLine("NIM Chat (type 'exit' to quit)\n");

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    history.Add(new ChatMessage("user", input));

    var request = new ChatRequest(model, history, MaxTokens: 1024, Temperature: 0.7);

    using var response = await http.PostAsJsonAsync("chat/completions", request, jsonOptions);
    response.EnsureSuccessStatusCode();

    var result = await response.Content.ReadFromJsonAsync<ChatResponse>(jsonOptions);
    var reply = result!.Choices[0].Message.Content;

    history.Add(new ChatMessage("assistant", reply));
    Console.WriteLine($"AI: {reply}\n");
}

record ChatMessage(string Role, string Content);
record ChatRequest(string Model, List<ChatMessage> Messages, int MaxTokens, double Temperature);
record ChatResponse(List<Choice> Choices);
record Choice(ChatMessage Message);