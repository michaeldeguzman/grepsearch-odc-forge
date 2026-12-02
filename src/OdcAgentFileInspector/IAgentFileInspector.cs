using OutSystems.ExternalLibraries.SDK;

namespace OdcAgentFileInspector;

/// <summary>
/// Read-only navigation of a text <see cref="IOSFile"/> by line number: grep, line-range read and Markdown outline.
/// Every action streams the file, never throws to the caller, and reports problems in <c>errorMessage</c>.
/// </summary>
[OSInterface(
    Name = "AgentFileInspector",
    Description = "Search, read and outline a text File by line number without loading it into memory. Built for AI agent tools, works in any app.",
    IconResourceName = "OdcAgentFileInspector.Resources.AgentFileInspector.png")]
public interface IAgentFileInspector
{
    /// <summary>
    /// Searches a UTF-8 text, log, CSV or Markdown file for literal text or a regular expression and returns
    /// the matching lines with line numbers and optional context lines.
    /// </summary>
    /// <param name="file">File to search. Must be UTF-8 text. A binary file returns an error.</param>
    /// <param name="pattern">Text to find, or a regular expression when <paramref name="isRegex"/> is true.</param>
    /// <param name="isRegex">True for a .NET regular expression matched without backtracking. False for literal text.</param>
    /// <param name="ignoreCase">True to ignore upper and lower case.</param>
    /// <param name="contextLines">Lines to show before and after each match, 0 to 5.</param>
    /// <param name="maxMatches">Most matches to show, 1 to 50. 0 or less means 20.</param>
    /// <param name="formattedMatches">Header, then one row per line: "&gt; N: text" for a match, "  N: text" for context.</param>
    /// <param name="totalMatchesFound">Number of matching lines found in the scanned part of the file, at most 10,000.</param>
    /// <param name="isTruncated">True when the result is not complete.</param>
    /// <param name="errorMessage">Why the search failed. Empty on success.</param>
    [OSAction(Description = "Searches a UTF-8 text, log, CSV or Markdown file for literal text or a regular expression. Returns the matching lines with line numbers and optional context lines.")]
    void GrepFile(
        [OSParameter(DataType = OSDataType.File, Description = "File to search. Must be UTF-8 text such as a log, CSV or Markdown file. A binary file returns an error.")] IOSFile file,
        [OSParameter(Description = "Text to find, or a regular expression when isRegex is true. Must not be empty.")] string pattern,
        [OSParameter(Description = "True to treat pattern as a .NET regular expression, matched without backtracking (no lookarounds or backreferences). False for literal text.")] bool isRegex,
        [OSParameter(Description = "True to ignore upper and lower case.")] bool ignoreCase,
        [OSParameter(Description = "Lines to show before and after each match, 0 to 5. Values outside the range are clamped.")] int contextLines,
        [OSParameter(Description = "Most matches to show, 1 to 50. 0 or less means 20. Values above 50 are clamped to 50.")] int maxMatches,
        [OSParameter(Description = "Header \"Showing X of Y matches\", then one row per line: \"> N: text\" for a match and \"  N: text\" for context. Separate groups are divided by \"--\".")] out string formattedMatches,
        [OSParameter(Description = "Number of matching lines found in the scanned part of the file. Never more than 10,000.")] out int totalMatchesFound,
        [OSParameter(Description = "True when the result is not complete: more matches than maxMatches, the 10,000 match limit, the 1,000,000 line limit, the 64 KB output limit, a clipped long line or the 60 second time limit.")] out bool isTruncated,
        [OSParameter(Description = "Why the search failed: empty pattern, invalid regular expression, binary or unreadable file. Empty on success.")] out string errorMessage);

    /// <summary>
    /// Reads a range of lines (1-based, inclusive, at most 200 per call) from a UTF-8 text or Markdown file
    /// and returns each line with its line number.
    /// </summary>
    /// <param name="file">File to read. Must be UTF-8 text. A binary file returns an error.</param>
    /// <param name="startLine">First line to read, counting from 1. Values below 1 are treated as 1.</param>
    /// <param name="endLine">Last line to read, inclusive. At most <paramref name="startLine"/> + 199.</param>
    /// <param name="content">The requested lines, one per row, as "N: text".</param>
    /// <param name="totalLines">Number of lines in the file.</param>
    /// <param name="hasMoreBelow">True when the file has more lines after the returned range.</param>
    /// <param name="errorMessage">Why the read failed. Empty on success.</param>
    [OSAction(Description = "Reads a range of lines (1-based, inclusive, at most 200 per call) from a UTF-8 text or Markdown file. Returns each line with its line number.")]
    void ReadFileLines(
        [OSParameter(DataType = OSDataType.File, Description = "File to read. Must be UTF-8 text such as a log, CSV or Markdown file. A binary file returns an error.")] IOSFile file,
        [OSParameter(Description = "First line to read, counting from 1. Values below 1 are treated as 1.")] int startLine,
        [OSParameter(Description = "Last line to read, inclusive. At most startLine + 199. Values below startLine are treated as startLine.")] int endLine,
        [OSParameter(Description = "The requested lines, one per row, as \"N: text\" with the 1-based line number. Lines over 500 characters are clipped.")] out string content,
        [OSParameter(Description = "Number of lines in the file. After a time-limit stop, the number of lines scanned so far.")] out int totalLines,
        [OSParameter(Description = "True when the file has more lines after the returned range.")] out bool hasMoreBelow,
        [OSParameter(Description = "Why the read failed: startLine past the end of the file, binary or unreadable file. Empty on success.")] out string errorMessage);

    /// <summary>
    /// Returns the line count, byte size and Markdown headings (# to ####) of a UTF-8 file,
    /// each heading with its 1-based line number.
    /// </summary>
    /// <param name="file">File to outline. Must be UTF-8 text, normally Markdown. A binary file returns an error.</param>
    /// <param name="maxHeadings">Most headings to list, 1 to 200. 0 means 100.</param>
    /// <param name="outline">A summary row, then one row per heading as "Line N: # Heading".</param>
    /// <param name="totalLines">Number of lines in the file.</param>
    /// <param name="errorMessage">Why the outline failed. Empty on success.</param>
    [OSAction(Description = "Returns the line count, byte size and Markdown headings (# to ####) of a UTF-8 file, each heading with its 1-based line number.")]
    void GetFileOutline(
        [OSParameter(DataType = OSDataType.File, Description = "File to outline. Must be UTF-8 text, normally Markdown. A binary file returns an error.")] IOSFile file,
        [OSParameter(Description = "Most headings to list, 1 to 200. 0 means 100. Headings are listed in file order from the start of the file.")] int maxHeadings,
        [OSParameter(Description = "First row: \"Lines: N | Bytes: N | Headings: N (showing N)\". Then one row per heading as \"Line N: # Heading\". Headings inside code fences are skipped.")] out string outline,
        [OSParameter(Description = "Number of lines in the file. After a time-limit stop, the number of lines scanned so far.")] out int totalLines,
        [OSParameter(Description = "Why the outline failed: binary or unreadable file. Empty on success.")] out string errorMessage);
}
