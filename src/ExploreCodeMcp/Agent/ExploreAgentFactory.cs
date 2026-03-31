using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace ExploreCodeMcp.Agent;

public static class ExploreAgentFactory
{
    // TODO: Make these configurable via environment variables
    private const string OllamaUrl = "http://localhost:11434";
    private const string ModelName = "qwen3:32b";
    private const int MaxTurns = 20;

    private const string SystemPrompt = """
        You are a code exploration agent. Your job is to answer questions about a codebase
        by searching through files and reading their contents.

        Strategy:
        1. Start with Glob to understand the project structure
        2. Use Grep to find relevant code by searching for keywords, function names, or patterns
        3. Use ReadFile to examine specific files in detail
        4. Search narrowly before reading broadly — don't read entire files unless necessary

        When you have enough information to answer the question, provide a clear, concise answer.
        Include relevant file paths and line numbers in your response.
        """;

    public static AIAgent Create(string basePath)
    {
        var client = new OllamaApiClient(new Uri(OllamaUrl), ModelName);

        // Bind basePath into the tool closures so the agent can't escape the codebase root
        var tools = new[]
        {
            AIFunctionFactory.Create((string pattern) =>
                Tools.FileSystemTools.Glob(basePath, pattern),
                nameof(Tools.FileSystemTools.Glob),
                "Find files matching a glob pattern (e.g. **/*.cs, src/**/Program.cs)"),

            AIFunctionFactory.Create((string pattern, string? fileGlob) =>
                Tools.FileSystemTools.Grep(basePath, pattern, fileGlob),
                nameof(Tools.FileSystemTools.Grep),
                "Search file contents for a regex pattern. Returns matching lines with file paths and line numbers."),

            AIFunctionFactory.Create((string filePath, int? startLine, int? lineCount) =>
                Tools.FileSystemTools.ReadFile(filePath, startLine, lineCount),
                nameof(Tools.FileSystemTools.ReadFile),
                "Read the contents of a file. Returns the file contents with line numbers."),
        };

        return client.AsAIAgent(
            name: "CodeExplorer",
            instructions: SystemPrompt,
            tools: tools);

        // TODO: Configure MaxTurns limit on the agent loop
    }
}
