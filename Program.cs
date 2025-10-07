using System;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.ComponentModel;
using System.ClientModel;
using Microsoft.Agents.AI.Workflows;
using OpenAI;
using OpenAI.Chat;


[Description("Gets the author of the story.")]
string GetAuthor() => "Make up a famous author name like J.K. Rowling, George R.R. Martin, Agatha Christie etc.";

[Description("Formats the story for display.")]
string FormatStory(string title, string author, string story) =>
    $"Title: {title}\nAuthor: {author}\n\n{story}";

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
    instructions: "You are a story writer that writes stories in 100-150 words.",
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

AgentRunResponse workflowResponse = await workflowAgent.RunAsync("Write a short story of Ethan Hunt");
// foreach (var message in response.Messages)
// {
//     int i = response.Messages.IndexOf(message) + 1;
//     Console.WriteLine($"Message: {i}");
//     Console.WriteLine($"{message.Role}: {message.Text}");
// }
// Console.WriteLine("Final Response:");

//Console.WriteLine(workflowResponse.Text);
Console.WriteLine(workflowResponse.Messages[workflowResponse.Messages.Count - 1].Text);

// await foreach (var update in workflowAgent.RunStreamingAsync("Write a story of a princess."))
// {
//     Console.Write(update);
// }