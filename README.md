<div align="center">

<img src="docs/logo.svg" alt="Meeting Tasks logo" width="112">

# Meeting Tasks

**Turn meetings into tasks with owners and due dates, automatically.**

A Windows desktop app that records your meeting, transcribes it on your PC, and uses AI to find every
commitment: who promised what, and by when. The tasks go to a built-in task tracker with timers, to Jira, or to both.

![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)
![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows&logoColor=white)
![AI](https://img.shields.io/badge/AI-Claude%20%7C%20ChatGPT%20%7C%20Gemini%20%7C%20Ollama-D97757)
![Whisper](https://img.shields.io/badge/Speech--to--text-Whisper%20(local)-111111)
[![Build](https://github.com/UsmanKhalid5423/MeetingTasks/actions/workflows/build.yml/badge.svg)](https://github.com/UsmanKhalid5423/MeetingTasks/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

<p>
  <a href="#download">Download</a> ·
  <a href="#features">Features</a> ·
  <a href="#ai-engine">Engines</a> ·
  <a href="#privacy">Privacy</a> ·
  <a href="#roadmap">Roadmap</a> ·
  <a href="#faq">FAQ</a> ·
  <a href="#build-from-source">Build</a> ·
  <a href="#feedback">Feedback</a>
</p>

![Demo: paste a transcript, extract tasks with AI, send them to the tracker](docs/demo.gif)

<sub>The 33-second demo above as a video: [docs/demo.mp4](docs/demo.mp4)</sub>

</div>

---

## Why

Meetings produce decisions and promises ("I'll send that by Friday"), and most of them end up only in someone's memory.
Meeting Tasks listens to the meeting, finds every action item, and makes sure each one has an owner, a due date and a
place to live. You review everything before it's sent anywhere.

## Use cases

| Who | How they use it |
|---|---|
| **Team leads and scrum masters** | Record the stand-up or sprint sync. The tasks land on the board or in Jira, already assigned to the right people. Nobody has to take notes. |
| **Project and delivery managers** | After a client call, review the extracted commitments, then send them to Jira as issues assigned to the matching Jira users, with due dates and priorities. |
| **Consultants and freelancers** | Track the time spent on each follow-up with one-click timers, then export a day or week of activity to CSV for invoicing. |
| **Individual contributors** | Use the "Me" filter to see only what *you* promised, and the calendar to see what's due this week. |
| **Teams on any meeting tool** | It works with Teams, Zoom, Google Meet in the browser, Slack huddles, Webex, Discord and more, because it records your PC's audio rather than plugging into a particular meeting service. |
| **Companies with an AI policy** | Use whichever AI your company has approved: Claude, ChatGPT/Codex, Gemini, Azure OpenAI, or a model running fully offline in Ollama or LM Studio, so meeting content never leaves the building. |
| **Existing transcripts** | Already have a `.vtt`, `.srt`, `.txt` or `.md` transcript from Teams or Zoom? Open it and extract tasks without recording anything. |

## Features

### Record any meeting, or paste a transcript

Press **Ctrl + Alt + R** from anywhere, or click record. The app captures your microphone and your computer's audio as
two separate tracks, so the transcript knows which lines are yours. It can also notice when a meeting app starts using
your microphone and offer to record.

![New meeting page with meeting detection and recent recordings](docs/images/01-new-meeting.png)

<details>
<summary><b>While recording</b></summary>

![Recording in progress with live level meters for you and the other participants](docs/images/02-recording.png)

</details>

### Transcribed on your PC, then AI finds the tasks

Speech-to-text runs **locally** with Whisper (whisper.cpp), so your meeting audio never leaves your PC. The AI then reads
the transcript and returns a summary plus a list of tasks. Each task has a title, an owner, a due date ("by Friday" becomes
a real date), a priority, and **the exact quote it came from**.

![Reviewing extracted tasks: owner, due date, priority and source quote](docs/images/03-review.png)

Edit anything, untick what you don't want, and choose where to send it: **My task tracker**, **Jira**, or both.

### Works with the AI you already have

Use an AI app that's **already installed and signed in on your PC**, with no API key needed: **Claude Code**, **OpenAI Codex CLI**
(your ChatGPT sign-in) or **Google Gemini CLI**. You can also run a model **fully offline with Ollama**, or use an **API key**
for Claude, OpenAI or Gemini. Anything with an OpenAI-compatible API works too: LM Studio, OpenRouter, Groq, Mistral,
DeepSeek, Azure OpenAI, vLLM and others. On **Auto**, the app picks the first one that's ready.

![Settings: choose any AI engine; Auto shows which one is ready](docs/images/07-settings.png)

### A task board with timers

Drag cards between *To do*, *In progress* and *Done*. Filter by person, or by **Me**. Start a timer on any task; the
running timer stays visible in the sidebar. Tasks that were sent to Jira show their issue key.

![Kanban board with priorities, Jira keys, due dates and tracked time](docs/images/04-tasks.png)

### Calendar and activity

See deadlines, progress and finished work day by day, and where your time went. Every event is logged (tasks created,
timers, completions, Jira issues, meetings) and can be exported to CSV.

| Calendar | Activity |
|---|---|
| ![Monthly calendar of due, in-progress and finished tasks](docs/images/05-calendar.png) | ![Weekly activity: time per day, time by task and timeline](docs/images/06-activity.png) |

### Jira integration

One Jira issue per task, assigned to the matching Jira user. If your project doesn't accept priority, due date or
assignee when an issue is created, the app creates the issue without them and writes those details into the description instead.

### Lives in the system tray

Closing the window keeps the app running in the tray, listening for meetings. It can start with Windows, and it shows a
notification when the tasks from a recording are ready to review.

### Light and dark mode

![Task board in dark mode](docs/images/08-dark-mode.png)

## How it works

```mermaid
flowchart LR
    A["Meeting audio<br/>(mic + PC sound)"] -->|"Ctrl+Alt+R or<br/>auto-detect"| B["Whisper<br/>on your PC"]
    T["Transcript file<br/>.txt .vtt .srt .md"] --> C
    B -->|transcript| C["AI finds the tasks<br/>Claude · ChatGPT · Gemini · Ollama"]
    C --> D{"You review<br/>and edit"}
    D --> E["My task tracker<br/>board · timers · calendar"]
    D --> F["Jira issues"]
```

1. **Capture**: the recorder writes two WAV tracks: your microphone ("you") and the system audio ("others").
2. **Transcribe**: Whisper turns both tracks into one transcript with speaker labels. The model is downloaded once, the first time you use it.
3. **Extract**: the AI engine you chose gets the transcript and the meeting date and returns strict JSON: a title, a summary, and tasks with an owner, due date, priority and evidence quote.
4. **Review**: nothing is sent until you approve it.
5. **Send**: the tasks go to the local tracker, to Jira, or both.

## Getting started

### Download

Get `MeetingTasks-win-x64.zip` from the [latest release](https://github.com/UsmanKhalid5423/MeetingTasks/releases/latest),
unzip it anywhere (for example `%LOCALAPPDATA%\Programs\MeetingTasks`), and run `MeetingTasks.exe`.
It's self-contained, so you don't need .NET installed. You also need an AI: an AI app installed on your PC, Ollama, or an API key (see below).

> Windows SmartScreen may warn you the first time, because the app isn't code-signed. Click **More info → Run anyway**.

### Requirements

- Windows 10 or 11
- [.NET 11 SDK](https://dotnet.microsoft.com/download) (only to build it)
- Microsoft Edge WebView2 Runtime (already included in Windows 11)
- One of these for the AI:
  - an AI app installed and signed in: [Claude Code](https://claude.com/claude-code), [Codex CLI](https://github.com/openai/codex) or [Gemini CLI](https://github.com/google-gemini/gemini-cli) (no API key needed), or
  - [Ollama](https://ollama.com) with any model (fully offline), or
  - an API key for Claude, OpenAI or Gemini, or any OpenAI-compatible server

### Build from source

```powershell
git clone https://github.com/UsmanKhalid5423/MeetingTasks.git
cd MeetingTasks
dotnet run
```

### Install it on your PC

This builds a self-contained copy that doesn't need .NET installed to run:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -o "$env:LOCALAPPDATA\Programs\MeetingTasks"
```

Then run `MeetingTasks.exe` from that folder, or pin it to Start. To update, close the app and run the same command again.

### Try it in 30 seconds

1. Open **New meeting**, click **Open file** and choose [`samples/sprint-sync.txt`](samples/sprint-sync.txt).
2. Click **Extract tasks** (or press **Ctrl + Enter**).
3. Review the four tasks the AI finds, then click **Send**.

## Configuration

All of these are on the **Settings** tab.

### AI engine

Pick any engine on the Settings tab. Each one shows whether it's ready, and **Auto** (the default) uses the first ready one
in this order:

| Engine | Needs | How it works |
|---|---|---|
| **Claude Code** | Claude Code installed and signed in | Runs `claude -p --json-schema … --tools ""`: no tools, so the transcript goes in and JSON comes out. |
| **Codex CLI** | `npm i -g @openai/codex`, then `codex login` (works with a ChatGPT plan) | Runs `codex exec` in a **read-only sandbox**, with the JSON schema enforced by `--output-schema`. |
| **Gemini CLI** | `npm i -g @google/gemini-cli`, then sign in with `gemini` | Runs `gemini -p --output-format json`. |
| **Ollama** | [Ollama](https://ollama.com) running and a model pulled (e.g. `ollama pull llama3.2`) | Calls `/api/chat` with the schema as `format`. **Nothing leaves your PC.** |
| **Claude API** | A key, `ANTHROPIC_API_KEY`, or `ant auth login` | Anthropic Messages API with structured output. Default model `claude-opus-5-5`. |
| **OpenAI API** | A key or `OPENAI_API_KEY` | Chat Completions with a strict JSON schema. Default model `gpt-5-mini`. |
| **Gemini API** | A key from Google AI Studio, `GEMINI_API_KEY` or `GOOGLE_API_KEY` | `generateContent` with a JSON schema. Default model `gemini-2.5-flash`. |
| **OpenAI-compatible** | A server URL and model (plus a key if the server needs one) | Any `/v1/chat/completions` server: LM Studio (`http://localhost:1234/v1`), OpenRouter, Groq, Mistral, DeepSeek, Azure OpenAI, vLLM… |

- **Installed apps:** these are found on your `PATH`, in `%USERPROFILE%\.local\bin` and in the npm global folder, or you can browse to them.
  Each one runs in an empty folder and gets the transcript through standard input.
- **API keys:** keys you paste in Settings are encrypted for your Windows account with DPAPI. If you leave a key empty,
  the provider's usual environment variable is used. You can change the model name for each provider.
- **Schema fallback:** if a server doesn't support JSON schemas, the app falls back to JSON mode, then to plain text with
  the schema in the prompt. It also accepts JSON wrapped in a code block.

### Jira (optional)

Enter your site URL (`https://your-team.atlassian.net`), your Atlassian email, an
[API token](https://id.atlassian.com/manage-profile/security/api-tokens), the project key and the issue type, then
click **Test Jira connection**.

### Recording

| Setting | Default | What it does |
|---|---|---|
| Speech model | `base` | `base` is fast, `small` is more accurate, `medium` is best on a fast PC, and `turbo` is large-v3-turbo. |
| Transcript language | auto | Detected automatically, or set it yourself (for example `en`, `ur`, `ar`). |
| Detect meetings | on | Offers to record when Teams, Zoom, Slack, Webex, Discord, Skype, WhatsApp, GoTo or a browser starts using the microphone. |
| Auto-record | off | Starts recording without asking when a meeting is detected. |
| Auto-stop | on | Stops recording when the meeting app releases the microphone. |
| Auto-extract | on | Runs the AI as soon as the transcript is ready. |
| Keep audio | off | Keeps the WAV files after transcription. |
| Run in background | on | Closing the window keeps the app in the tray. |
| Start with Windows | off | Starts the app hidden in the tray when you sign in. |

## Privacy

- **Audio stays on your PC.** Transcription runs locally. Only the transcript *text* is sent to the AI engine you choose. With Ollama or another local server, nothing leaves your PC at all.
- **Consent.** While recording, the app reminds you to tell the other participants. Make sure you follow your organization's rules and local laws on recording.
- **Secrets are encrypted.** The API key and Jira token are stored with Windows DPAPI, so only your Windows account can read them.
- **No telemetry.** Data lives in `%APPDATA%\MeetingTasks`:

```
%APPDATA%\MeetingTasks
├── data.json          tasks and activity log
├── settings.json      settings (secrets encrypted)
├── models\            Whisper models, downloaded once
└── recordings\{id}\   meta.json, transcript.txt (and audio, if kept)
```

## Project structure

| File | What it does |
|---|---|
| [`Program.cs`](Program.cs) | Entry point. Runs a single instance (a second launch brings the window to the front) and supports `--background`. |
| [`AppForm.cs`](AppForm.cs) | The window, tray icon, global hotkey, start-with-Windows, and WebView2 host for the UI. |
| [`Bridge.cs`](Bridge.cs) | Message bridge between the web UI and C#: state, tasks, recordings, settings and Jira. |
| [`wwwroot/`](wwwroot) | The UI (HTML, CSS and vanilla JS), served from a virtual host inside WebView2. |
| [`MeetingDetector.cs`](MeetingDetector.cs) | Detects meetings by asking the Windows audio engine which apps have the microphone open, with the privacy log behind the taskbar mic icon as a backup. |
| [`Recorder.cs`](Recorder.cs) | Records the microphone and system audio (WASAPI loopback) to two WAV tracks with NAudio. |
| [`Transcriber.cs`](Transcriber.cs) | Local Whisper transcription with Whisper.net: downloads the model and merges the two tracks into a labeled transcript. |
| [`RecordingService.cs`](RecordingService.cs) | The pipeline: record → transcribe → extract, with progress, retry and recovery after a crash. |
| [`TaskExtractor.cs`](TaskExtractor.cs) | The prompt, the JSON schema, the hand-off to the chosen engine, and forgiving parsing of the answer. |
| [`AiEngines.cs`](AiEngines.cs) | Every AI engine: what's ready, the Auto order, and the status shown in Settings. |
| [`CliEngines.cs`](CliEngines.cs) | Finds and runs installed AI apps headlessly: Claude Code, Codex CLI and Gemini CLI. |
| [`HttpEngines.cs`](HttpEngines.cs) | Ollama, the OpenAI API, the Gemini API and OpenAI-compatible servers, with schema fallbacks. |
| [`JiraClient.cs`](JiraClient.cs) | Jira Cloud REST v3: test the connection, look up users, create issues with a fallback. |
| [`Store.cs`](Store.cs) | JSON storage, timers, activity log and DPAPI-encrypted secrets. |
| [`Models.cs`](Models.cs) | Data types: tasks, time sessions, settings, recordings. |

**Built with** .NET 11 WinForms, WebView2, [NAudio](https://github.com/naudio/NAudio),
[Whisper.net](https://github.com/sandrohanea/whisper.net), the [Anthropic .NET SDK](https://github.com/anthropics/anthropic-sdk-csharp)
and plain `HttpClient` for Ollama, OpenAI and Gemini.

## Troubleshooting

| Problem | Fix |
|---|---|
| "AI not set up" in the sidebar | Open Settings: install one of the AI apps, start Ollama, or add an API key. The status line shows what's missing. |
| An installed AI app is "not found" | Set its location on the Settings tab with **Browse** (for npm installs, choose the `.cmd` file in `%APPDATA%\npm`). |
| "Couldn't finish the extraction" with a login message | Open a terminal and sign in again: `claude` then `/login`, `codex login`, or `gemini`. |
| A small local model returns bad JSON | Use a bigger model (for example `qwen2.5:14b` or `llama3.1:8b`). The app already retries without the schema and accepts JSON in a code block. |
| The app says WebView2 is missing | Install the [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2). |
| The first transcription is slow | The Whisper model downloads once, the first time. After that, use `base` for speed or `small` for accuracy. |
| A recording shows "Interrupted" | The app closed while it was processing. Click **Retry** on the recording. |
| Jira issues have no assignee | The owner's name didn't match a Jira user, or the project doesn't allow setting an assignee. The details are written into the description instead. |

## Roadmap

Done:

- [x] Record any meeting app (mic and system audio), with automatic meeting detection
- [x] Local Whisper transcription with automatic language detection
- [x] Any AI: installed apps (Claude Code, Codex CLI, Gemini CLI), Ollama, or an API key
- [x] Task tracker with timers, calendar, activity log and Jira export

Planned:

- [ ] Every Whisper language in the language list
- [ ] A "Tasks language" setting, so tasks come out in your language whatever language the meeting was in
- [ ] Optional cloud transcription (Gemini or OpenAI) for people who prefer accuracy over keeping audio local
- [ ] Speaker names instead of "You" and "Others"
- [ ] More places to send tasks

Have an idea? [Suggest a feature](https://github.com/UsmanKhalid5423/MeetingTasks/issues/new?template=feature_request.yml).

## FAQ

**Does my meeting audio leave my PC?**
No. Whisper transcribes on your PC. Only the transcript text goes to the AI you pick, and with Ollama even that stays local.

**Does a bot join my call?**
No. The app records your own microphone and your PC's speaker output, so nobody else in the meeting sees anything new. Tell the other people that you're recording.

**Does Claude (or ChatGPT, or Gemini) do the transcription?**
No. Whisper turns speech into text. The AI only reads that text and finds the tasks.

**Which languages does it understand?**
Whisper detects the language by itself and handles mixed languages reasonably well. For better accuracy, pick the `small`, `medium` or `turbo` speech model.

**Do I need an API key?**
No. If Claude Code, Codex CLI or Gemini CLI is installed and signed in, the app uses it. Ollama needs no account at all.

**Does it work offline?**
Yes, with Ollama. Only the first download of the Whisper model needs the internet.

**Is it free?**
Yes, and open source under the MIT license. If you use an API key, the provider charges you for what you use.

**Mac or Linux?**
Not yet. It's a Windows app (WASAPI audio and WebView2).

## Feedback

- Found a bug? [Report it](https://github.com/UsmanKhalid5423/MeetingTasks/issues/new?template=bug_report.yml) and include the AI engine and Windows version.
- Want something added? [Suggest a feature](https://github.com/UsmanKhalid5423/MeetingTasks/issues/new?template=feature_request.yml).
- Like it? A ⭐ on the repo helps other people find it.

## Contributing

Issues and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) for the development setup, and
[SECURITY.md](SECURITY.md) to report a security problem privately. Changes are listed in [CHANGELOG.md](CHANGELOG.md).

## License

[MIT](LICENSE) © 2026 Usman Khalid
