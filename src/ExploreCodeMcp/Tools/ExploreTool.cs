using System.ComponentModel;
using ModelContextProtocol.Server;
using ExploreCodeMcp.Agent;

namespace ExploreCodeMcp.Tools;

[McpServerToolType]
public class ExploreTool
{
    [McpServerTool, Description("Explore a codebase to answer a question using an agentic search loop backed by a local LLM")]
    public static async Task<string> ExploreCodebase(
        [Description("The question to answer about the codebase")] string question,
        [Description("The root directory of the codebase to explore")] string path)
    {
        var agent = ExploreAgentFactory.Create(path);
        var response = await agent.RunAsync(question);
        return response.ToString();
    }
}
