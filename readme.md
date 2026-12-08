![Microsoft Agent Framework](./media/MAF-Github.png)

# Mastering Microsoft Agent Framework in C#

Source code and practical examples for the Training Boss course **Mastering Microsoft Agent Framework in C#**, by **Lino Tadros | The Training Boss**.

## Update

- All code has been updated to Agent Framework 1.29.0 as of December 8th 2026
- The GitHub Copilot lab has been changed due to breaking changes in 1.29.0

## Dependency

- The code is currently using Microsoft Agent Framework NuGet package version 1.29.0
- All the projects have been upgraded to .NET 11 (`net11.0`) and require the **.NET 11 SDK**
- All projects that use .NET User Secrets share a single store named `TTB-AgentFramework-csharp`

## Overview

This repository accompanies the course with hands-on C# examples for building AI agents and agent-based applications using Microsoft Agent Framework.

The examples progress from connecting to language models and creating conversational agents to integrating tools, working with external knowledge, managing conversation state, and coordinating multiple agents through workflows. Use the code to follow the lessons, experiment with the concepts, and reinforce your understanding through practice.

## Topics Covered

The course examples explore:

- **Model integration:** Working with cloud-hosted and local models across multiple providers.
- **Agent fundamentals:** Configuring instructions, generating responses, streaming output, and maintaining conversations.
- **Tools and extensibility:** Function calling, Model Context Protocol (MCP), agent skills, and using agents as tools.
- **Structured and multimodal interactions:** Structured output, image understanding and generation, and PDF input.
- **Knowledge and retrieval:** Embeddings, vector stores, semantic search, and agentic retrieval-augmented generation (RAG).
- **Context and persistence:** Context providers, stored chat history, and semantic caching.
- **Application integration and diagnostics:** AG-UI, development interfaces, and OpenTelemetry.
- **Workflow orchestration:** Sequential and concurrent execution, handoffs, group conversations, and human participation.

## Who This Repository Is For

This repository is intended for C# and .NET developers who want practical experience building applications with AI agents. Familiarity with C#, asynchronous programming, NuGet packages, and basic API integration will help you get the most from the examples.

The accompanying [lessons](https://thetrainingboss.com/course/microsoft-agent-framework-fundamentals-csharp/) provide the explanations, demonstrations, and context behind the code.

## Prerequisites

Before running the examples, prepare the following:

- **.NET 11 SDK** for the projects targeting `net11.0`. Verify your installation with `dotnet --version`.
- A C# development environment, such as Visual Studio or Visual Studio Code with C# tooling.
- Git to clone the repository.
- Access to the model provider or local model runtime required by the example you choose.

Some examples also require additional services, model deployments, tools, or supporting resources. Configure these as demonstrated in the corresponding course lesson. You only need the dependencies for the examples you intend to run.

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/TheTrainingBoss/TTB-AgentFramework-csharp.git
cd TTB-AgentFramework-csharp
```

### 2. Open the solution

Open `TTB-AgentFramework-csharp.sln` at the repository root in your development environment, then select the example associated with your current lesson. All example projects are located under `src`.

### 3. Configure the selected example

Review its source code and configure the required credentials, endpoints, model names, deployment names, and service connections.

Configuration varies between examples. Several use .NET User Secrets, while others contain values that must be supplied or adjusted before execution. For examples that load User Secrets, set the exact configuration keys referenced in the code.

#### User Secrets

Every project that loads User Secrets uses the same `UserSecretsId`, `TTB-AgentFramework-csharp`, so a secret only needs to be set once to be available to all examples. Set secrets from any of those project directories, for example:

```bash
cd src/02-AzureOpenAIDemo
dotnet user-secrets set "endpoint" "<your-endpoint>"
dotnet user-secrets set "apikey" "<your-api-key>"
dotnet user-secrets list
```

The secrets are stored outside the repository in:

- Windows: `%APPDATA%\Microsoft\UserSecrets\TTB-AgentFramework-csharp\secrets.json`
- macOS/Linux: `~/.microsoft/usersecrets/TTB-AgentFramework-csharp/secrets.json`

Keep API keys and other credentials out of version control. Use User Secrets or another appropriate configuration mechanism when adapting the examples.

### 4. Restore and run

From the repository root, enter the selected project's directory under `src`, then restore and run it. For example:

```bash
cd src/01-OpenAIDemo
dotnet restore
dotnet run
```

Alternatively, set the project as the startup project in your IDE and run it there. Examples involving a client, server, or external service may require additional startup steps described in the lesson.

## Repository Organization

The root-level `TTB-AgentFramework-csharp.sln` references the course examples in numbered folders under `src`. Each example focuses on a specific concept, with supporting code and assets included where needed. Repository images remain in `media`.

Follow the course sequence for a guided learning path, or return to individual examples when reviewing a topic.

## Working with the Examples

For the best learning experience:

- Follow the corresponding lesson before modifying an example.
- Run the original code with your own configuration, then experiment with prompts, tools, models, and workflows.
- Use the package versions declared in the project files when reproducing the course demonstrations.
- Confirm that your selected model and provider support the features used by the example.

Model availability, service capabilities, and SDK APIs can change over time. Differences in package versions or provider configuration may require adjustments.

These examples are designed for instruction and experimentation. Before adapting them for production, review authentication, error handling, data protection, reliability, and operational requirements.

Cloud model and service usage may incur charges under your provider's pricing.

## Questions and Feedback

For questions about the lessons, use the [Github Discussions Forum](https://github.com/TheTrainingBoss/TTB-AgentFramework-csharp/discussions). To report a reproducible code issue, open an [issue](https://github.com/TheTrainingBoss/TTB-AgentFramework-csharp/issues/) in this repository and include the relevant example, steps to reproduce, and error details. Remove credentials and sensitive information before sharing logs or configuration.

## License

The source code is licensed under the [MIT License](LICENSE).