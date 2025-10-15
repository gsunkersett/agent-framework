using System;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;
using System.ComponentModel;
using System.ClientModel;
using Microsoft.Agents.AI.Workflows;
using OpenAI;
using OpenAI.Chat;
using System.IO; // Added for file operations
using System.Net.Http; // Added for downloading images

public static class ImagesWithAgent
{
    [Description("Generates an image based on a prompt.")]
    public static string GenerateImage(string prompt) 
    {
        Console.WriteLine($"Generating image for prompt: {prompt}");
        // In a real scenario, this would call an image generation API and return the image URL.
        return "https://example.com/generated_image.png"; // Placeholder URL
    }

    [Description("Saves an image from a URL to disk.")]
    public static async Task<string> SaveImage(string imageUrl, string filename)
    {
        try
        {
            // In a real scenario, this would download the image from the URL.
            // For demonstration, we'll create a dummy file.
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), filename);
            await File.WriteAllTextAsync(filePath, $"Dummy image content for {imageUrl}");
            return $"Image saved to {filePath}";
        }
        catch (Exception ex)
        {
            return $"Error saving image: {ex.Message}";
        }
    }

    [Description("Describes the content of an image.")]
    public static string DescribeImage(string imageUrl) => 
        $"Describe the content of the image located at: {imageUrl}. Navigate to the link. If no image is found, respond with 'No image found.'";

    public static async Task RunImageWorkflow()
    {
        IChatClient chatClient = 
            new ChatClient(
                    "gpt-4.1-mini",
                    new ApiKeyCredential(Environment.GetEnvironmentVariable("GITHUB_TOKEN")!),
                    new OpenAIClientOptions { Endpoint = new Uri("https://models.github.ai/inference") })
                .AsIChatClient();


        AIAgent imageDescriber = new ChatClientAgent(
            chatClient,
            new ChatClientAgentOptions
            {
                Name = "Image Describer",
                Instructions = "You describe the content of images provided by users.",
                ChatOptions = new ChatOptions
                {
                    Tools = [AIFunctionFactory.Create(DescribeImage)],
                },
            });

        Microsoft.Extensions.AI.ChatMessage message = new(ChatRole.User, [
            new TextContent("What do you see in this image?"),
            //new UriContent("https://images.unsplash.com/photo-1738724350709-af0c40ef3e39?q=80&w=2787&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D", "image/jpeg"),
            new UriContent("https://media-cldnry.s-nbcnews.com/image/upload/t_fit-1000w,f_auto,q_auto:best/rockcms/2025-10/251010-Portland-protest-1-aa-1146-7eb1c4.jpg", "image/jpeg"),
        ]);

        Console.WriteLine("Sending message to Image Describer agent...");
        AgentRunResponse agentResponse = await imageDescriber.RunAsync(message);    
        Console.WriteLine(agentResponse.Text);
    }
}