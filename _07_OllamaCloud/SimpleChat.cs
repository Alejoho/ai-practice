using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OllamaSharp;
using System.Text;

namespace _07_OllamaLocal;

public static class SimpleChat
{
    public static async Task Run()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Services.AddChatClient(new OllamaApiClient("http://machost:11434", "qwen2.5:0.5b"));

        var app = builder.Build();

        var chat = app.Services.GetRequiredService<IChatClient>();

        var messages = new List<ChatMessage>();

        while (true)
        {
            Console.Write("You: ");

            var input = Console.ReadLine();

            Console.WriteLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }

            messages.Add(new ChatMessage(ChatRole.User, input));

            Console.Write("AI: ");

            var response = new StringBuilder();

            await foreach (var update in chat.GetStreamingResponseAsync(messages))
            {
                Console.Write(update.Text);
                response.Append(update.Text);
            }

            messages.Add(new ChatMessage(ChatRole.Assistant, response.ToString()));

            Console.WriteLine('\n');
        }
    }
}
