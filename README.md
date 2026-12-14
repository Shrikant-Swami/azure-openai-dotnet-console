# Azure OpenAI .NET Chat Assistant

A console-based AI Chat Assistant built using .NET and Azure OpenAI.

## Features

- Azure AI Foundry integration
- Azure OpenAI GPT model deployment
- Multi-turn conversations
- Context-aware responses
- Configuration-driven setup
- Secure API authentication
- Clean .NET console interface

## Tech Stack

- .NET 8
- C#
- Azure AI Foundry
- Azure OpenAI
- GPT-4.1-mini
- Azure SDK

## Project Structure

```
AISetupDemo/
│
├── Program.cs
├── appsettings.json
├── AISetupDemo.csproj
└── README.md
```

## Configuration

Update `appsettings.json`:

```json
{
  "AzureOpenAI": {
    "Endpoint": "YOUR_ENDPOINT",
    "ApiKey": "YOUR_API_KEY",
    "DeploymentName": "gpt-4.1-mini-1"
  }
}
```

## Packages

```bash
dotnet add package Azure.AI.OpenAI
dotnet add package OpenAI
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.Json
```

## Run Project

```bash
dotnet restore
dotnet run
```

## Sample Output

```text
AI Assistant ready!

You: What is Azure OpenAI?

AI: Azure OpenAI is Microsoft's managed service that provides access to OpenAI models through Azure infrastructure, security, and enterprise governance.
```

## Learning Outcomes

This project demonstrates:

- Azure OpenAI integration
- AI model deployment consumption
- Secure configuration management
- Chat Completion API usage
- Multi-turn conversation handling
- Enterprise AI application development

## Future Enhancements

- ASP.NET Core Web API
- Blazor Frontend
- Prompt Templates
- Semantic Kernel Integration
- Streaming Responses
- RAG Implementation
- Azure AI Search Integration
- Chat History Persistence

## Author

Shrikant Swami

---

⭐ If you found this project useful, consider giving it a star.