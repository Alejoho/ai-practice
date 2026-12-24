using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System.ClientModel;

namespace _05_AgentFrameworkChat;

public static class SimpleQuestion
{
    public static async Task Run()
    {
        #region Configuration

        var apiKey = Environment.GetEnvironmentVariable("FCC_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set your Api Key in env vars with the key 'FCC_API_KEY'.");
            return;
        }

        const string model = "nvidia_nim/nvidia/nemotron-3.5-super-vl-120b-a12b";

        #endregion

        #region Chat

        IChatClient chat = new OpenAIClient(
                new ApiKeyCredential(apiKey),
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri("http://127.0.0.1:8082/v1/")
                })
            .GetChatClient(model)
            .AsIChatClient();

        #endregion

        // 1st question

        string question = "In one sentence explain dependency injection";

        Console.WriteLine(question);
        Console.WriteLine();

        ChatResponse response = await chat.GetResponseAsync(question);

        Console.WriteLine(response.Text);
        Console.WriteLine();

        // 2nd question

        question = "Show me a really short example of that using C#.";

        Console.WriteLine(question);
        Console.WriteLine();

        response = await chat.GetResponseAsync(question);

        Console.WriteLine(response.Text);
    }
}
