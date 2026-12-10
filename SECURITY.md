# Security policy

## Reporting a vulnerability

Please **don't** open a public issue for a security problem. Report it privately through
[GitHub security advisories](https://github.com/UsmanKhalid5423/MeetingTasks/security/advisories/new) instead.
Include the steps to reproduce it and what an attacker could do with it. You'll get a reply as soon as possible.

## Supported versions

Only the latest release gets security fixes.

## How the app handles your data

- Meeting audio is recorded and transcribed on your PC. Only the transcript text is sent to the AI engine you choose,
  and only when you extract tasks. With Ollama or another local server, nothing leaves your PC.
- Installed AI apps are locked down. They run in an empty folder and get the transcript through standard input.
  Claude Code gets no tools (`--tools ""`), and Codex CLI runs in a read-only sandbox.
- API keys (Claude, OpenAI, Gemini, OpenAI-compatible) and the Jira API token are encrypted with Windows DPAPI for your
  Windows account. If a key is left empty, the provider's usual environment variable is used.
- The UI runs in WebView2 from a local virtual host with a strict Content Security Policy. Links open in your default browser.
- All data stays in `%APPDATA%\MeetingTasks`. The app sends no telemetry.
