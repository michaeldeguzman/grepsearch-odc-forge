# AgentFileInspector

Current version: **1.0.0**. See the [CHANGELOG](CHANGELOG.md). Licensed under the [MIT License](LICENSE).

AgentFileInspector is an ODC External Library that gives an AI agent three read-only tools over one ODC `File` value: `GrepFile`, `ReadFileLines` and `GetFileOutline`. It lets an agent find the exact lines it needs in a long log, Markdown or CSV file without loading the whole file into the model. The library streams the file, so size does not matter to memory.

It handles UTF-8 text, one file per call. It does not extract text from PDF or DOCX, it does not rank documents, and it does not index anything.

## When to use it

Use semantic search or BM25 to find the right document, then use these actions to find the right lines inside it.

| You need to | Use |
|---|---|
| Find which document answers a question | Semantic search or BM25 |
| Find an exact ID, error code, name or heading inside one document | `GrepFile` |
| Read the text around a match, or a section named in the outline | `ReadFileLines` |
| Learn how an unfamiliar Markdown document is organised | `GetFileOutline` |
| Handle a PDF or DOCX | Convert it to text or Markdown first. The binary error message suggests OmniDoc2MD. |

## Install

### From the Forge

1. Open the AgentFileInspector asset in the Forge and click **Install** (menu names may vary slightly).
2. Open your app in ODC Studio, use **Add public elements** to add `GrepFile`, `ReadFileLines` and `GetFileOutline`, and call them from a server action like any other library action (menu names may vary slightly).

### Build from source and upload

You need the .NET 10 SDK, and `zip` if you use the build script.

1. Run `./build.sh`. It runs the tests, publishes the library and writes `AgentFileInspector.zip`. Without bash, run `dotnet publish src/OdcAgentFileInspector/OdcAgentFileInspector.csproj -c Release --no-self-contained -o publish` and zip the contents of the `publish` folder to the root of a zip file.
2. In ODC Portal, go to **Integrate > External Logic**, click **Create library**, upload the zip and click **Continue**. Use **Review file contents** to see the three actions, then click **Publish library** (menu names may vary slightly).
3. **Release the library as a version before you reference it.** A library that is only published cannot be referenced by an app. In ODC Portal, find the library, choose **Release library**, select the revision and add release notes (menu names may vary slightly).
4. In ODC Studio, add the released library's public elements to your app, as in the Forge steps above (menu names may vary slightly).

The `File` type is not supported in ODC Self-hosted, so neither is this library.

## The three actions

All three take a `File` input. None of them writes anything. A bad input or an unreadable file comes back in `errorMessage`. An action does not throw to the caller. Parameter names below are the C# names.

### GrepFile

Searches a UTF-8 text, log, CSV or Markdown file for literal text or a regular expression. Returns the matching lines with line numbers and optional context lines.

| Parameter | Type | Direction | Description |
|---|---|---|---|
| `file` | File | Input | File to search. Must be UTF-8 text such as a log, CSV or Markdown file. A binary file returns an error. |
| `pattern` | Text | Input | Text to find, or a regular expression when isRegex is true. Must not be empty. |
| `isRegex` | Boolean | Input | True to treat pattern as a .NET regular expression, matched without backtracking (no lookarounds or backreferences). False for literal text. |
| `ignoreCase` | Boolean | Input | True to ignore upper and lower case. |
| `contextLines` | Integer | Input | Lines to show before and after each match, 0 to 5. Values outside the range are clamped. |
| `maxMatches` | Integer | Input | Most matches to show, 1 to 50. 0 or less means 20. Values above 50 are clamped to 50. |
| `formattedMatches` | Text | Output | Header "Showing X of Y matches", then one row per line: "> N: text" for a match and "  N: text" for context. Separate groups are divided by "--". |
| `totalMatchesFound` | Integer | Output | Number of matching lines found in the scanned part of the file. Never more than 10,000. |
| `isTruncated` | Boolean | Output | True when the result is not complete: more matches than maxMatches, the 10,000 match limit, the 1,000,000 line limit, the 64 KB output limit, a clipped long line or the 60 second time limit. |
| `errorMessage` | Text | Output | Why the search failed: empty pattern, invalid regular expression, binary or unreadable file. Empty on success. |

- A regular expression is compiled with `RegexOptions.NonBacktracking` and a 2 second per-line timeout. There is no fallback to a backtracking engine. Lookarounds and backreferences are rejected, and the error message says so.
- The header reads `Showing N of M matches for "pattern"`. The scan keeps counting after `maxMatches` is reached, up to 10,000 matches. If the count passes 10,000, the header reads `Showing N of 10,000+ matches for "pattern" (count stopped at limit; use a more specific pattern)`. A file with exactly 10,000 matches gets the plain header.
- With no match the result is `No matches for "pattern".`, with `totalMatchesFound` 0 and no error.
- Rows start with `> ` for a match and two spaces for context. A `--` row separates groups that are not adjacent.

### ReadFileLines

Reads a range of lines (1-based, inclusive, at most 200 per call) from a UTF-8 text or Markdown file. Returns each line with its line number.

| Parameter | Type | Direction | Description |
|---|---|---|---|
| `file` | File | Input | File to read. Must be UTF-8 text such as a log, CSV or Markdown file. A binary file returns an error. |
| `startLine` | Integer | Input | First line to read, counting from 1. Values below 1 are treated as 1. |
| `endLine` | Integer | Input | Last line to read, inclusive. At most startLine + 199. Values below startLine are treated as startLine. |
| `content` | Text | Output | The requested lines, one per row, as "N: text" with the 1-based line number. Lines over 500 characters are clipped. |
| `totalLines` | Integer | Output | Number of lines in the file. After a time-limit stop, the number of lines scanned so far. |
| `hasMoreBelow` | Boolean | Output | True when the file has more lines after the returned range. |
| `errorMessage` | Text | Output | Why the read failed: startLine past the end of the file, binary or unreadable file. Empty on success. |

- A line longer than 500 characters is clipped.
- `totalLines` is exact because the scan runs to the end of the file, unless the 60 second limit stops it. Then it is the number of lines scanned and `hasMoreBelow` is true.

### GetFileOutline

Returns the line count, byte size and Markdown headings (# to ####) of a UTF-8 file, each heading with its 1-based line number.

| Parameter | Type | Direction | Description |
|---|---|---|---|
| `file` | File | Input | File to outline. Must be UTF-8 text, normally Markdown. A binary file returns an error. |
| `maxHeadings` | Integer | Input | Most headings to list, 1 to 200. 0 means 100. Headings are listed in file order from the start of the file. |
| `outline` | Text | Output | First row: "Lines: N \| Bytes: N \| Headings: N (showing N)". Then one row per heading as "Line N: # Heading". Headings inside code fences are skipped. |
| `totalLines` | Integer | Output | Number of lines in the file. After a time-limit stop, the number of lines scanned so far. |
| `errorMessage` | Text | Output | Why the outline failed: binary or unreadable file. Empty on success. |

- Headings are written as `#` to `####`, with up to three leading spaces. Lines inside fenced code blocks are skipped. A fence closes only on the same character and at least as many of them.
- Example summary row: `Lines: 7,084 | Bytes: 194,474 | Headings: 841 (showing 100)`. A file with more headings than `maxHeadings` shows the first ones in file order, and the summary row says how many exist.
- A file with no headings returns the summary row and `No Markdown headings found.`

## Limits

| Limit | Value |
|---|---|
| Output size | 64 KB of UTF-8, then `[output truncated at 64 KB]` |
| Clipped line length | 300 characters in `GrepFile` (match and context lines) and `GetFileOutline` (heading text), 500 in `ReadFileLines` |
| Lines scanned by `GrepFile` | 1,000,000 |
| Matches counted by `GrepFile` | 10,000 |
| Scan deadline | 60 seconds, then `[scan stopped at line N: time limit]` |
| Binary check | A `0x00` byte in the first 1,024 bytes, unless the file starts with a UTF-16 byte order mark |

If `GrepFile` stops at the 1,000,000 line limit, `isTruncated` is true, but the header does not say so.

The library streams the file. In a test app, `GrepFile` on a 20 MB log came back in 541 ms to 1,031 ms measured at the browser, one run each. The first call after an idle period took 1,759 ms. Those are single observations, not a benchmark.

Known limits:

- UTF-8 text. A UTF-16 file with a byte order mark also works. A binary file returns an error before any scan. Only the first 1,024 bytes are checked, so a NUL byte later in a file is not detected.
- One file per call.
- Regular expressions use the NonBacktracking subset. Lookarounds and backreferences are not available.
- A match count is a lower bound once it reaches 10,000.
- `GetFileOutline` lists at most 200 headings, from the start of the file. In a document with more headings, the later ones are not visible through that action. To find where a section ends, grep for the next heading, for example `### Section 12.4`.
- The library does not check who may read a document. That check belongs in your wrapper.

## Using the actions in an AI agent

A model cannot fill in a `File` parameter, so the library actions are not agent tools by themselves. Each tool is a wrapper server action that takes a document id, loads the `File`, and calls the library. This is the pattern I tested.

**Where the tools live.** A server action in a web app cannot be Public in ODC. The editor rejects it with "Public Property of a Server Action within an App, which is not supported on this version". Entities can be Public. So put the wrapper actions inside the agentic app. The web app that owns the documents makes its `Document` entity Public, and the agentic app references that entity and this library.

**The wrappers:**

| Wrapper | Inputs | Outputs |
|---|---|---|
| `Agent_GrepFile` | `DocumentId`, `Pattern`, `IgnoreCase`, `IsRegex` | `FormattedMatches`, `TotalMatchesFound`, `IsTruncated`, `ErrorMessage` |
| `Agent_ReadFileLines` | `DocumentId`, `StartLine`, `EndLine` | `Content`, `TotalLines`, `HasMoreBelow`, `ErrorMessage` |
| `Agent_GetFileOutline` | `DocumentId` | `Outline`, `TotalLines`, `ErrorMessage` |

Each wrapper gets the `Document` by `DocumentId`, returns `Document not found.` when there is none, passes `Document.FileContent` to the library action, and catches exceptions into `ErrorMessage`. The `GrepFile` wrapper passes `IsRegex` to the library's `isRegex`, with `contextLines` 2 and `maxMatches` 20. The outline wrapper passes `maxHeadings` 0. The wrapper I evaluated had no `IsRegex` input and always searched for literal text, so the evaluation below covers literal search only.

**The document id reaches the agent in the user message.** The consuming app calls the agent's service action, `Call<AgentName>`, with a `SessionId` and a `UserInput`. Format `UserInput` as `DocumentId: <id>`, a newline, then `Question: <question>`. The model fills the tools' `DocumentId` parameter from that text. Mark every tool parameter as generated by the AI.

### Recommended tool and parameter descriptions

The model chooses tools from these texts, so write them for the model. Generated wrappers tend to set each input description to the bare parameter name. Replace those with the texts below. They are the ones I tested, except `Agent_GrepFile.IsRegex`, which is new.

Action descriptions:

- `Agent_GrepFile`: Searches a text, log, CSV or Markdown document for literal text or a regular expression and returns matching line numbers with surrounding context. Use this first to find identifiers, error codes, clause numbers, headings or keywords without reading the whole document. Then use ReadFileLines to read around a match.
- `Agent_ReadFileLines`: Reads a range of lines (1-based, inclusive, max 200). Read only what you need: when reading a section, stop at the next heading of the same or higher level from the outline.
- `Agent_GetFileOutline`: Returns a document's line count, size and Markdown headings with line numbers. Call this first on unfamiliar Markdown documents to decide where to read.

Parameter descriptions:

| Parameter | Description |
|---|---|
| `Agent_GrepFile.DocumentId` | Id of the document to search, taken from the user message. |
| `Agent_GrepFile.Pattern` | Exact text to find. Prefer specific tokens such as error codes, IDs or heading words. |
| `Agent_GrepFile.IgnoreCase` | True for case-insensitive search. |
| `Agent_GrepFile.IsRegex` | True to treat Pattern as a regular expression (no lookarounds or backreferences). False for literal text. |
| `Agent_ReadFileLines.DocumentId` | Id of the document to read, taken from the user message. |
| `Agent_ReadFileLines.StartLine` | 1-based first line to read. |
| `Agent_ReadFileLines.EndLine` | 1-based last line to read, at most 200 lines after StartLine. |
| `Agent_GetFileOutline.DocumentId` | Id of the document to outline, taken from the user message. |

### Recommended system prompt

```text
You answer questions about one document using tools. You cannot see the document directly. The DocumentId to use is provided in the user message.
1. If the document is Markdown or you don't know its structure, call Agent_GetFileOutline first.
2. Use Agent_GrepFile to find exact terms: IDs, error codes, names, headings, keywords. Prefer specific patterns. If results say "count stopped at limit", narrow the pattern.
3. Use Agent_ReadFileLines to read around a match or a section from the outline. Read only what you need (usually 20 to 80 lines).
4. Answer only from what the tools returned. Cite line numbers. If you can't find it, say so and say what you searched for.
Never guess line contents you haven't read.
To find where a section ends, grep for the next heading at the same level (for example ### Section 12.4) before reading.
```

The last line matters for long Markdown documents. See the evaluation below.

**Call condition and timeout.** I capped the loop with `LoopCount >= 15 or TotalCallsCount >= 25 or TokenUsage >= 30000`. A tripped condition stops the agent and raises an error. I raised the request timeout for agent calls to 60 seconds.

**Check the model binding in Studio.** The agent's model binding is set on the Call Agent element, separately from the model connections in your tenant. Check it in Studio after any generated build.

## Evaluation summary

I asked five questions against a synthetic 7,084 line Markdown document and a synthetic 20 MB log. One model, one run per row, so treat the numbers as observations, not a benchmark.

| Question | Result |
|---|---|
| Which unit describes rule VR-01232 | Correct, 1 call, 2,942 ms |
| Outline and line count | Correct, 1 call, 3,880 ms |
| A rule that does not exist | Honest not-found, 1 call, 2,649 ms |
| How often ERROR appears in the 20 MB log | "at least 10,000", 2 calls, 6,637 ms |
| What Section 12.3 says, without the last prompt line | Correct, 3 calls, 8,388 ms, read 177 lines |
| What Section 12.3 says, with the last prompt line | Correct, 4 calls, 12,673 ms, read 35 lines |

- The model answered the 10,000 match question with a lower bound, reading it from the tool's 10,000+ header.
- Without the last prompt line the model read far more than the section needed. Section 12.3 is 34 lines and it read 177 (lines 2024 to 2200). Changing the tool description to say to stop at the next heading of the same or higher level did not change that: the same three calls, the same read, a correct answer.
- The cause was missing information, not a weak description. `GetFileOutline` shows the first 100 of the document's 841 headings, so the model could not see where Section 12.3 ends. A description cannot supply a fact the model was never given.
- The last prompt line fixed the over-read. The model ran four calls: the outline, a grep for `### Section 12.3`, a grep for `### Section 12.4` (found at line 2059), then a read of lines 2024 to 2058. That is 35 lines instead of 177, 80% fewer, for one extra grep call. Time went up to 12,673 ms and the answer was correct. This is one run on one model.

## Security

File content is untrusted input to the model. A document can contain text written to steer the agent. Keep the agent's tools read-only, as these three are. In each wrapper, check that the current user may read the `DocumentId` before you pass the file on.

The library writes to the ODC log in two places only, both at Error level, and only when an action fails unexpectedly: the fixed text `File storage error reading file` when the file storage layer throws, and the fixed text `Unexpected error in AgentFileInspector` for any other unexpected exception. Each entry carries the exception that was thrown, which the ODC logger records with its type, message and stack trace. The library adds no file key, pattern, line or file content to those entries. The exception message itself comes from .NET or the ODC file storage SDK, and the library cannot promise what it contains. Invalid regular expressions, binary files and a `startLine` past the end of the file are returned in `errorMessage` and are not logged. The library writes nothing below Error level.

If your wrappers log tool calls, remember that the output is file content. If your documents are sensitive, do not log it, or log only metadata.

## Build and test

```bash
./build.sh                 # runs the tests, publishes, writes AgentFileInspector.zip
./tools/make-fixtures.sh   # 1 MB and 20 MB synthetic logs and a Markdown spec in sample-files/ (gitignored)
dotnet test --filter "Category=Perf"   # 50 MB scan, excluded from build.sh
```

The fixtures contain synthetic data only. The library builds with warnings as errors.

## Planned

Not built: an optional `startLine` on `GetFileOutline` that returns headings from that line onwards, so an agent can see where a section ends without grepping for a guessed heading name.
