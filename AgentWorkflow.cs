using System;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.ComponentModel;
using System.ClientModel;
using Microsoft.Agents.AI.Workflows;
using OpenAI;
using OpenAI.Chat;

public static class AgentWorkflow
{
    [Description("Gets the author of the story.")]
    public static string GetAuthor()
    {
        string[] authors = { "Ian Fleming", "Ethan Hawke", "Dan Brown" };
        Random rand = new Random();
        return authors[rand.Next(authors.Length)];
    }

    [Description("Formats the story for display.")]
    public static string FormatStory(string title, string author, string story) =>
        $"Title: {title}\nAuthor: {author}\n\n{story}";

    [Description("Gets the current weather for a location.")]
    public static string GetWeather(string location) =>
        $"The current weather in {location} is sunny with a temperature of 75°F.";
    
    public static async Task RunStoryWorkflow()
    {
        // Create an OllamaApiClient to access the Ollama service
        // OllamaApiClient chatClient = new(new Uri("http://localhost:11434"), "llama3.2");


        IChatClient chatClient =
            new ChatClient(
                    "gpt-4.1-mini",
                    new ApiKeyCredential(Environment.GetEnvironmentVariable("GITHUB_TOKEN")!),
                    new OpenAIClientOptions { Endpoint = new Uri("https://models.github.ai/inference") })
                .AsIChatClient();

        // Create a ChatClientAgent using the OllamaApiClient
        AIAgent writer = new ChatClientAgent(
            chatClient,
            instructions: "You are a story writer that writes stories in 100-150 words. Use the included tools to get author names and format the story.",
            name: "Story Writer",
            tools: [AIFunctionFactory.Create(GetAuthor), AIFunctionFactory.Create(FormatStory)]

        );

        AIAgent editor = new ChatClientAgent(
            chatClient,
            new ChatClientAgentOptions
            {
                Name = "Story Editor",
                Instructions = "Enhance the story, fix the grammar, do character development and make it more interesting but under 300 words",
            });

        // Create a workflow that connects writer to editor
        Workflow workflow =
            AgentWorkflowBuilder
                .BuildSequential(writer, editor);

        AIAgent workflowAgent = await workflow.AsAgentAsync();

        AgentRunResponse workflowResponse = await workflowAgent.RunAsync("Write a short story about Aliens visiting Earth");

        foreach (var message in workflowResponse.Messages)
        {
            if (message.Contents != null)
            {
                foreach (var content in message.Contents)
                {
                    if (content is FunctionCallContent functionCall)
                    {
                        Console.WriteLine($"Function Call: {functionCall.Name}({string.Join(", ", functionCall.Arguments)})");
                    }
                    // else if (content is TextContent text)
                    // {
                    //     Console.WriteLine($"Text: {text.Text}");
                    // }
                }
            }
        }

        Console.WriteLine(workflowResponse.Messages[workflowResponse.Messages.Count - 1].Text);
    }
}
