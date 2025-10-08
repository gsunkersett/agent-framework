# Copilot Instructions for `agent-framework`

This project demonstrates the use of `Microsoft.Agents.AI` for building AI agents and workflows in C#. It integrates with both OllamaSharp (for local LLMs) and OpenAI (via GitHub's inference endpoint) for chat client capabilities.

## Big Picture Architecture

The core of this project revolves around the `Microsoft.Agents.AI` library.
- **AIAgent**: The base interface for AI agents.
- **ChatClientAgent**: A concrete implementation of `AIAgent` that uses an `IChatClient` to interact with an LLM.
- **IChatClient**: An interface for interacting with chat models. The project uses `OllamaApiClient` (commented out) and `OpenAI.Chat.ChatClient` (active) as implementations.
- **AgentWorkflowBuilder**: Used to create sequential workflows of agents, allowing for complex multi-agent interactions.

The `Program.cs` file sets up and runs a sequential workflow where a "Story Writer" agent generates a story, and a "Story Editor" agent refines it.

## Critical Developer Workflows

### Building the Project

The project is a standard .NET 9.0 console application.
To build the project, navigate to the project root (`/Users/gs/repos/agent-framework`) and run:
```bash
dotnet build
```

### Running the Project

To run the compiled application, from the project root:
```bash
dotnet run
```

### External Dependencies

- **Microsoft.Agents.AI**: Core agent framework.
- **Microsoft.Agents.AI.Workflows**: For building agent workflows.
- **Microsoft.Extensions.AI.OpenAI**: Integration with OpenAI services.
- **OllamaSharp**: Integration with Ollama for local LLMs (currently commented out in `Program.cs`).
- **OpenAI**: The official OpenAI .NET client library.

## Project-Specific Conventions and Patterns

- **Agent Definition**: Agents are defined using `new ChatClientAgent(...)`, providing an `IChatClient`, `instructions`, `name`, and optionally `tools`.
- **Tooling**: Agents can be equipped with tools (functions) using `AIFunctionFactory.Create(MethodName)`. See `GetAuthor` and `FormatStory` in `Program.cs` for examples.
- **Workflows**: Sequential workflows are built using `AgentWorkflowBuilder.BuildSequential(agent1, agent2, ...)`.
- **OpenAI Configuration**: The OpenAI `ChatClient` is configured to use `gpt-4.1-mini` and an `ApiKeyCredential` from the `GITHUB_TOKEN` environment variable, with the endpoint `https://models.github.ai/inference`.

## Key Files and Directories

- `Program.cs`: Contains the main application logic, agent definitions, and workflow setup.
- `agent-framework.csproj`: Defines project dependencies and target framework.
