# Contributing to Meeting Tasks

Thanks for helping. Bug reports, ideas and pull requests are all welcome.

## Reporting a bug or asking for a feature

Open an [issue](https://github.com/UsmanKhalid5423/MeetingTasks/issues/new/choose) using the template.
Before you attach logs or screenshots, remove any meeting content, names, API keys and Jira tokens.

## Development setup

You need Windows 10 or 11, the [.NET 11 SDK](https://dotnet.microsoft.com/download), and an AI to test with. Any of these
works: Claude Code, Codex CLI or Gemini CLI signed in; Ollama with a model; or an API key.

```powershell
git clone https://github.com/UsmanKhalid5423/MeetingTasks.git
cd MeetingTasks
dotnet run
```

Then turn on the repo's git hooks (once per clone):

```powershell
git config core.hooksPath .githooks
```

The `commit-msg` hook removes AI attribution lines from commit messages, such as `Co-authored-by: Claude`, Copilot,
ChatGPT/Codex, Gemini or Cursor trailers and "Generated with …" footers. You can use any AI assistant you like, but
commits stay credited to the people who made them, and AI tools never appear as contributors.

The app keeps its data in `%APPDATA%\MeetingTasks`. To start with a clean slate, close the app and rename that folder.
Rename it back afterwards to get your data back.

### Where things are

- **C#** (`*.cs`): the window, tray, recording, transcription, AI engines, Jira and storage.
  See the [project structure](README.md#project-structure) table in the README.
- **UI** (`wwwroot/`): plain HTML, CSS and JavaScript with no build step, shown in WebView2.
  The UI talks to C# through `call(method, args)` in `app.js`, and `Bridge.cs` handles each method.
- **Sample**: `samples/sprint-sync.txt` is a quick way to test extraction without recording anything.
- **Adding an AI engine**: add it to `AiEngine` in `Models.cs`, then to `AiEngines.cs` (detection and Auto order),
  to `TaskExtractor.ExtractAsync`, and to the engine buttons in `renderSettings()` in `app.js`. If it speaks the OpenAI
  chat completions API, it already works through **OpenAI-compatible**.

Debug builds have the WebView2 developer tools turned on: right-click the UI and choose **Inspect**.

## Pull requests

1. Fork the repo and create a branch from `main`.
2. Keep each change focused, and follow the existing code style (`.editorconfig`).
3. Make sure `dotnet build` passes. CI builds every pull request.
4. For UI changes, include a screenshot. Check light and dark mode.
5. Describe what you changed and how you tested it. Don't include AI attribution lines in commits or the PR description.

## Releasing (maintainers)

Update `CHANGELOG.md` and `<Version>` in `MeetingTasks.csproj`, then push a tag:

```powershell
git tag v1.1.0
git push origin v1.1.0
```

The **Build** workflow publishes a self-contained `MeetingTasks-win-x64.zip` and creates the GitHub release.

## License

By contributing, you agree that your contributions are licensed under the [MIT License](LICENSE).
