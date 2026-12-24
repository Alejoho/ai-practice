using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

namespace _05_AgentFrameworkChat;

public static class TrueChat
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

        while (true)
        {
            Console.Write("You: ");

            var input = Console.ReadLine();

            Console.WriteLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }

            Console.Write("Mentor: ");

            await foreach (var update in agent.RunStreamingAsync(input, session))
            {
                Console.Write(update.Text);
            }
            Console.WriteLine('\n');
        }
    }
}