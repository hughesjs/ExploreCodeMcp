using System.ComponentModel;
using Microsoft.Extensions.AI;

namespace ExploreCodeMcp.Tools;

/// <summary>
/// File system tools available to the inner explore agent.
/// These are NOT MCP tools — they are agent tools invoked by the local LLM.
/// </summary>
public static class FileSystemTools
{
    [Description("Find files matching a glob pattern (e.g. **/*.cs, src/**/Program.cs)")]
    public static string Glob(
        [Description("The root directory to search from")] string basePath,
        [Description("The glob pattern to match")] string pattern)
    {
        // TODO: Implement using Microsoft.Extensions.FileSystemGlobbing
        throw new NotImplementedException();
    }

    [Description("Search file contents for a regex pattern. Returns matching lines with file paths and line numbers.")]
    public static string Grep(
        [Description("The root directory to search from")] string basePath,
        [Description("The regex pattern to search for")] string pattern,
        [Description("Optional glob to filter which files to search (e.g. *.cs)")] string? fileGlob = null)
    {
        // TODO: Implement using System.Text.RegularExpressions + file enumeration
        throw new NotImplementedException();
    }

    [Description("Read the contents of a file. Returns the file contents with line numbers.")]
    public static string ReadFile(
        [Description("The absolute path to the file to read")] string filePath,
        [Description("Optional starting line number (1-based)")] int? startLine = null,
        [Description("Optional number of lines to read")] int? lineCount = null)
    {
        // TODO: Implement with line number formatting
        throw new NotImplementedException();
    }
}
