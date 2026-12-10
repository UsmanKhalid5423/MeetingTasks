# Changelog

All notable changes to this project are listed here.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.0.2] - 2026-12-10

### Fixed
- Meeting detection didn't notice meetings on some Windows builds, because Windows stopped updating the microphone privacy log it relied on. It now asks the Windows audio engine which apps have the microphone open, and keeps the privacy log as a backup.

## [1.0.1] - 2026-12-10

### Added
- New logo, used for the app icon, the window, the tray icon and the sidebar.
- README: a link bar under the badges, plus Roadmap, FAQ and Feedback sections.

## [1.0.0] - 2026-12-10

### Added
- Extract tasks from a meeting transcript with AI: title, owner, due date, priority and the quote each task came from.
- Works with any AI. AI apps installed on the PC use your existing sign-in (Claude Code, OpenAI Codex CLI, Google Gemini CLI). Ollama runs fully offline. API keys work for Claude, OpenAI and Gemini, and so does any OpenAI-compatible server (LM Studio, OpenRouter, Groq, Mistral, DeepSeek, Azure OpenAI…).
- Auto mode picks the first engine that's ready. Settings shows the live status of every engine.
- JSON schema enforcement on every engine that supports it, with fallbacks to JSON mode and to forgiving parsing for those that don't.
- Meeting recording of your microphone and the computer's audio, started with Ctrl+Alt+R, from the tray, or when a meeting is detected.
- Meeting detection for Teams, Zoom, Slack, Webex, Discord, Skype, WhatsApp, GoTo and browser meetings.
- Local transcription with Whisper, with speaker labels for you and the others, and a choice of models and languages.
- Review step: edit or untick tasks before they're sent anywhere.
- Task tracker: a board with drag and drop, filters, per-task timers, a calendar and an activity log with CSV export.
- Jira Cloud integration: one issue per task, assigned to the matching user, with a fallback when the project doesn't accept some fields.
- System tray app that can start with Windows, runs as a single instance, and has light and dark themes.

[Unreleased]: https://github.com/UsmanKhalid5423/MeetingTasks/compare/v1.0.2...HEAD
[1.0.2]: https://github.com/UsmanKhalid5423/MeetingTasks/releases/tag/v1.0.2
[1.0.1]: https://github.com/UsmanKhalid5423/MeetingTasks/releases/tag/v1.0.1
[1.0.0]: https://github.com/UsmanKhalid5423/MeetingTasks/releases/tag/v1.0.0
