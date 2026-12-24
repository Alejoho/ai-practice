using Microsoft.SemanticKernel;
using System.Text;

namespace _06_SemanticKernelChat;

public static class FirstExample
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

        StringBuilder chatPrompt = new();

        while (true)
        {
            Console.Write("You: ");

            var input = Console.ReadLine();

            Console.WriteLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                break;
            }

            chatPrompt.Append(
                $"""
        <message role=\"user\">{input}</message>"
        """
            );

            Console.Write("Mentor: ");

            var response = await kernel.InvokePromptAsync(chatPrompt.ToString());

            Console.WriteLine(response);

            chatPrompt.Append(
                $"""
        <message role=assistant><![CDATA[{response}]]></message>"
        """
            );

            Console.WriteLine();
        }

    }
}