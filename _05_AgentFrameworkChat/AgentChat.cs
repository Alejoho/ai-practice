using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace _05_AgentFrameworkChat;

public static class AgentChat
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

        #region Agent

        AIAgent agent = new OpenAIClient(
                new ApiKeyCredential(apiKey),
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri("http://127.0.0.1:8082/v1/")
                })
            .GetChatClient(model)
            .AsAIAgent("You are a concise senior .NET mentor. Answer in 3 lines or fewer.");

        AgentSession session = await agent.CreateSessionAsync();

        #endregion

        // 1st question

        string question = "In one sentence explain dependency injection";

        Console.WriteLine(question);
        Console.WriteLine();

        AgentResponse response = await agent.RunAsync(question, session);

        Console.WriteLine(response.Text);
        Console.WriteLine();

        // 2nd question

        question = "Show me a really short example of that using C#.";

        Console.WriteLine(question);
        Console.WriteLine();

        response = await agent.RunAsync(question, session);

        Console.WriteLine(response.Text);
    }
}
