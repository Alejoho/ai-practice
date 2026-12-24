using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text;

namespace _06_SemanticKernelChat;

public static class StreamingExample
{
    public static async Task Run()
    {
        var apiKey = Environment.GetEnvironmentVariable("FCC_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("Please set your Api Key in env vars with the key 'FCC_API_KEY'.");
            return;
        }

        const string model = "nvidia_nim/nvidia/nemotron-3.5-super-vl-120b-a12b";

        var kernelBuilder = Kernel.CreateBuilder();

        kernelBuilder.AddOpenAIChatCompletion(model, new Uri("http://127.0.0.1:8082/v1/"), apiKey);

        var kernel = kernelBuilder.Build();

        var chat = kernel.GetRequiredService<IChatCompletionService>();

        ChatHistory chatHistory = new();

        while (true)
        {
            Console.Write("You: ");

            var input = Console.ReadLine();

            Console.WriteLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }

            chatHistory.AddUserMessage(input);

            Console.Write("Mentor: ");

            StringBuilder response = new();

            await foreach (var update in chat.GetStreamingChatMessageContentsAsync(chatHistory))
            {
                response.Append(update.Content);
                Console.Write(update.Content);
            }

            chatHistory.AddAssistantMessage(response.ToString());

            Console.WriteLine('\n');
        }
    }
}