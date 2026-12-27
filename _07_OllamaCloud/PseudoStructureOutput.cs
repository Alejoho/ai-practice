using _07_OllamaLocal.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OllamaSharp;

namespace _07_OllamaLocal;

public static class PseudoStructureOutput
{
    public static async Task Run()
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Services.AddChatClient(new OllamaApiClient("http://machost:11434", "qwen2.5:0.5b"));

        var app = builder.Build();

        var chat = app.Services.GetRequiredService<IChatClient>();

        var posts = Directory.GetFiles("posts").Take(5).ToArray();

        foreach (var post in posts)
        {
            string promt =
            $$"""
            You will receive an input text and the desired output format.
            You need to analyze the text and produce the desired output format.
            You not allow to change code, text, or other references.

            # Desired response

            Only provide a RFC8259 compliant JSON response following this format without deviation.

            {
               "title": "Title pulled from the front matter section",
               "tags": "Array of tags based on analyzing the article content. Tags should be lowercase."
            }

            # Article content:

            {{File.ReadAllText(post)}}
            """;

            var response = await chat.GetResponseAsync<PostCategoryModel>(promt);
            Console.WriteLine(
                $"{response.Result.Title}. Tags: {string.Join(", ", response.Result.Tags)}");
        }
    }
}
