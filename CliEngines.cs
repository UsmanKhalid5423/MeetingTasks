using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace MeetingTasks;

/// <summary>
/// Runs AI apps installed on this PC in headless mode, so the app uses the person's existing sign-in instead of an
/// API key: Claude Code (`claude -p`), OpenAI Codex CLI (`codex exec`) and Google Gemini CLI (`gemini -p`).
/// Each one runs in an empty folder, gets the transcript through stdin and returns JSON.
/// </summary>
public static class CliRunner
{
    /// <summary>An empty folder to run the AI apps in, so they find no project files or instructions.</summary>
    public static string WorkDir
    {
        get
        {
            var dir = Path.Combine(Store.Folder, "ai-work");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    /// <summary>
    /// Finds an installed command: the path set in Settings, then PATH, then the usual install folders
    /// (native installers, npm global, %USERPROFILE%\.local\bin). npm installs a .cmd wrapper; extraPaths can
    /// point at the real executable inside the package instead.
    /// </summary>
    public static string? Find(string? overridePath, string command, params string[] extraPaths)
    {
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            var p = overridePath.Trim().Trim('"');
            return File.Exists(p) ? p : null;
        }

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        var candidates = new List<string>(extraPaths.Select(Environment.ExpandEnvironmentVariables));
        var dirs = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(d => d.Trim('"'))
            .Concat([Path.Combine(home, ".local", "bin"), Path.Combine(roaming, "npm"), Path.Combine(local, "Programs", command)]);
        foreach (var dir in dirs)
        foreach (var ext in new[] { ".exe", ".cmd", ".bat" })
            candidates.Add(Path.Combine(dir, command + ext));

        return candidates.FirstOrDefault(File.Exists);
    }

    public sealed record Result(string Stdout, string Stderr, int ExitCode);

    /// <summary>Starts <paramref name="exe"/>, writes <paramref name="stdin"/>, and waits up to 10 minutes.</summary>
    public static async Task<Result> RunAsync(string exe, IEnumerable<string> args, string stdin, string displayName, CancellationToken ct)
    {
        var psi = new ProcessStartInfo(exe)
        {
            WorkingDirectory = WorkDir,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
        };
        foreach (var arg in args) psi.ArgumentList.Add(arg);
        // Ask npm-based CLIs for plain output without colors or update prompts.
        psi.Environment["NO_COLOR"] = "1";
        psi.Environment["CI"] = "1";

        using var process = new Process { StartInfo = psi };
        try
        {
            process.Start();
        }
        catch (Win32Exception e)
        {
            throw new ExtractionException($"Could not start {displayName} ({exe}): {e.Message}");
        }

        using var _ = ct.Register(() =>
        {
            try { process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
        });

        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();
        try
        {
            await process.StandardInput.WriteAsync(stdin);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // The process exited before reading its input; its output explains why.
        }

        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(10));
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); } catch (InvalidOperationException) { }
            throw new ExtractionException($"{displayName} took more than 10 minutes and was stopped.");
        }
        ct.ThrowIfCancellationRequested();

        return new Result(await stdoutTask, await stderrTask, process.ExitCode);
    }

    /// <summary>The most useful part of a failed run's output, for an error message.</summary>
    public static string Detail(Result r)
    {
        var detail = (r.Stderr.Trim().Length > 0 ? r.Stderr : r.Stdout).Trim();
        return detail.Length > 600 ? detail[^600..] : detail;
    }

    public static bool LooksLikeAuthProblem(string text) =>
        text.Contains("login", StringComparison.OrdinalIgnoreCase) || text.Contains("log in", StringComparison.OrdinalIgnoreCase) ||
        text.Contains("auth", StringComparison.OrdinalIgnoreCase) || text.Contains("API key", StringComparison.OrdinalIgnoreCase) ||
        text.Contains("sign in", StringComparison.OrdinalIgnoreCase) || text.Contains("401", StringComparison.Ordinal);
}

/// <summary>Claude Code: `claude -p --json-schema` with no tools.</summary>
public static class ClaudeCode
{
    public static string? Find(string? overridePath = null) => CliRunner.Find(overridePath, "claude",
        @"%USERPROFILE%\.local\bin\claude.exe",
        @"%APPDATA%\npm\node_modules\@anthropic-ai\claude-code\bin\claude.exe");

    public static async Task<string> RunAsync(string exe, string systemPrompt, string prompt, string jsonSchema, CancellationToken ct)
    {
        var result = await CliRunner.RunAsync(exe,
        [
            "-p",
            "--output-format", "json",
            "--json-schema", jsonSchema,
            "--system-prompt", systemPrompt,
            "--tools", "",              // text in, JSON out: no file, shell or web access
            "--strict-mcp-config",      // don't start the user's MCP servers
            "--no-session-persistence", // don't fill the user's session history
        ], prompt, "Claude Code", ct);
        return ReadResult(result);
    }

    /// <summary>Pulls structured_output out of Claude Code's `--output-format json` result.</summary>
    internal static string ReadResult(CliRunner.Result r)
    {
        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(r.Stdout);
        }
        catch (JsonException)
        {
            var detail = CliRunner.Detail(r);
            throw new ExtractionException($"Claude Code exited with code {r.ExitCode}.\n\n{detail}{LoginHint(detail)}");
        }

        using (doc)
        {
            var root = doc.RootElement;
            var isError = root.TryGetProperty("is_error", out var e) && e.ValueKind == JsonValueKind.True;
            var message = root.TryGetProperty("result", out var m) && m.ValueKind == JsonValueKind.String ? m.GetString() ?? "" : "";

            if (!isError && root.TryGetProperty("structured_output", out var output) && output.ValueKind == JsonValueKind.Object)
                return output.GetRawText();

            if (!isError && message.TrimStart().StartsWith('{'))
                return message; // older CLIs put the JSON in "result"

            var subtype = root.TryGetProperty("subtype", out var s) ? s.GetString() : null;
            var reason = message.Length > 0 ? message : subtype ?? "no result";
            throw new ExtractionException($"Claude Code couldn't finish the extraction: {reason}{LoginHint(reason)}");
        }
    }

    private static string LoginHint(string text) => CliRunner.LooksLikeAuthProblem(text)
        ? "\n\nOpen a terminal, run `claude`, and sign in with /login. Then try again."
        : "";
}

/// <summary>OpenAI Codex CLI: `codex exec` in a read-only sandbox, with the JSON schema enforced by --output-schema.</summary>
public static class CodexCli
{
    public static string? Find(string? overridePath = null) => CliRunner.Find(overridePath, "codex",
        @"%APPDATA%\npm\node_modules\@openai\codex\vendor\x86_64-pc-windows-msvc\codex\codex.exe",
        @"%APPDATA%\npm\node_modules\@openai\codex\vendor\aarch64-pc-windows-msvc\codex\codex.exe");

    public static async Task<string> RunAsync(string exe, string systemPrompt, string prompt, string jsonSchema, CancellationToken ct)
    {
        var id = Guid.NewGuid().ToString("N");
        var schemaFile = Path.Combine(CliRunner.WorkDir, $"schema-{id}.json");
        var outFile = Path.Combine(CliRunner.WorkDir, $"codex-{id}.txt");
        await File.WriteAllTextAsync(schemaFile, jsonSchema, ct);
        try
        {
            var result = await CliRunner.RunAsync(exe,
            [
                "exec",
                "--skip-git-repo-check",       // the empty work folder isn't a git repo
                "--sandbox", "read-only",      // it can't change anything on this PC
                "--color", "never",
                "--output-schema", schemaFile,
                "--output-last-message", outFile,
                "-",                           // read the prompt from stdin
            ], $"{systemPrompt}\n\n{prompt}", "Codex CLI", ct);

            var answer = File.Exists(outFile) ? await File.ReadAllTextAsync(outFile, ct) : "";
            if (answer.Trim().Length > 0) return answer;
            if (result.ExitCode == 0 && result.Stdout.Contains('{')) return result.Stdout;

            var detail = CliRunner.Detail(result);
            var hint = CliRunner.LooksLikeAuthProblem(detail) ? "\n\nOpen a terminal and run `codex login`. Then try again." : "";
            throw new ExtractionException($"Codex CLI couldn't finish the extraction (exit code {result.ExitCode}).\n\n{detail}{hint}");
        }
        finally
        {
            File.Delete(schemaFile);
            File.Delete(outFile);
        }
    }
}

/// <summary>Google Gemini CLI: `gemini -p` with JSON output. It has no schema option, so the prompt asks for the JSON shape.</summary>
public static class GeminiCli
{
    private const string Instruction = "Follow the instructions in the input above and reply with only the JSON object.";

    public static string? Find(string? overridePath = null) => CliRunner.Find(overridePath, "gemini");

    public static async Task<string> RunAsync(string exe, string systemPrompt, string prompt, CancellationToken ct)
    {
        var input = $"{systemPrompt}\n\n{prompt}";
        var result = await CliRunner.RunAsync(exe, ["-p", Instruction, "--output-format", "json"], input, "Gemini CLI", ct);

        // Versions before --output-format existed: run again and read plain text.
        if (result.ExitCode != 0 && CliRunner.Detail(result).Contains("output-format", StringComparison.OrdinalIgnoreCase))
            result = await CliRunner.RunAsync(exe, ["-p", Instruction], input, "Gemini CLI", ct);

        var text = ReadResponse(result.Stdout, out var error);
        if (error is null && text.Contains('{')) return text;

        var detail = error ?? CliRunner.Detail(result);
        var hint = CliRunner.LooksLikeAuthProblem(detail) ? "\n\nOpen a terminal, run `gemini`, and sign in. Then try again." : "";
        throw new ExtractionException($"Gemini CLI couldn't finish the extraction (exit code {result.ExitCode}).\n\n{detail}{hint}");
    }

    /// <summary>`--output-format json` prints {"response": "...", "stats": {...}} or {"error": {...}}; otherwise it's plain text.</summary>
    internal static string ReadResponse(string stdout, out string? error)
    {
        error = null;
        var start = stdout.IndexOf('{');
        if (start < 0) return stdout;
        try
        {
            using var doc = JsonDocument.Parse(stdout[start..]);
            var root = doc.RootElement;
            if (root.TryGetProperty("response", out var r) && r.ValueKind == JsonValueKind.String) return r.GetString() ?? "";
            if (root.TryGetProperty("error", out var e))
            {
                error = e.ValueKind == JsonValueKind.Object && e.TryGetProperty("message", out var m) ? m.GetString() : e.ToString();
                return "";
            }
        }
        catch (JsonException) { }
        return stdout;
    }
}
