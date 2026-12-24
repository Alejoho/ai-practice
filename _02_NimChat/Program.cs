using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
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

//using var http = new HttpClient { BaseAddress = new Uri("https://integrate.api.nvidia.com/v1/") };
using var http = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:8082/v1/") };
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

    var request = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
    {
        Content = JsonContent.Create(
            new ChatRequest(model, history, 1024, 0.7, true),
            options: jsonOptions
        )
    };

    using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
    if (!response.IsSuccessStatusCode)
    {
        var errorBody = await response.Content.ReadAsStringAsync();
        Console.Error.WriteLine($"FCC request failed with {(int)response.StatusCode} ({response.StatusCode}):");
        Console.Error.WriteLine(errorBody);
        history.RemoveAt(history.Count - 1);
        continue;
    }

    using var stream = await response.Content.ReadAsStreamAsync();
    using var reader = new StreamReader(stream);

    var replyBuilder = new StringBuilder();
    Console.Write($"AI: ");

    while (await reader.ReadLineAsync() is { } line)
    {
        if (!line.StartsWith("data: "))
        {
            continue;
        }

        var data = line["data: ".Length..];

        if (data == "[DONE]")
        {
            break;
        }

        var chunk = JsonSerializer.Deserialize<ChatStreamChunk>(data, jsonOptions);
        var token = chunk?.Choices.FirstOrDefault()?.Delta.Content;
        if (string.IsNullOrEmpty(token))
        {
            continue;
        }

        Console.Write(token);
        replyBuilder.Append(token);
    }
    Console.WriteLine("\n");
    history.Add(new ChatMessage("assistant", replyBuilder.ToString()));
}

record ChatMessage(string Role, string Content);
record ChatRequest(string Model, List<ChatMessage> Messages, int MaxTokens, double Temperature, bool Stream = false);
record ChatResponse(List<Choice> Choices);
record Choice(ChatMessage Message);

record ChatStreamChunk(List<StreamChoice> Choices);
record StreamChoice(Delta Delta);
record Delta(string? Content);