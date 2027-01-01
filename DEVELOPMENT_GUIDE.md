# PomoBar development prompt guide

This is the detailed prompt library for [Objective 1](VISION.md), alongside the concise [ROADMAP.md](ROADMAP.md). The supplied guide is preserved below; its historical status labels, suggested commits, and immediate-next-step advice are examples, not current instructions or permission to commit, push, or publish.

## Current position and project-specific corrections

- Project setup, Git/GitHub setup, and the console integration (guide milestones 1–3) are user-confirmed. Existing AGENTS.md already contains Prompt 0's learning instructions.
- Guide milestones 4–9 and following/multi-display extensions are user-confirmed. Phase 4 local preparation is complete: milestone 10 passed 203 checks; milestone 11 produced a standalone package whose smoke scenarios the user confirmed; milestone 12 has a local readiness record and publication instructions. No push, tag or publication is authorised. Use ROADMAP.md and RELEASE_VALIDATION.md for the current release state and remaining manual/publication decisions.
- This guide's numbering differs from the original ROADMAP.md. Follow this guide's order from now on; the original WPF steps remain useful smaller tasks within guide milestone 5.
- The verified endpoint for Pomotroid 1.7.1 is `ws://127.0.0.1:1314/ws`. Use `/ws` wherever a pasted prompt below omits it.
- Existing console output includes completed-or-skipped work rounds; the API cannot distinguish completed from skipped. Preserve that limitation and label.
- The pasted visual timeline is an archived HTML code block; Markdown viewers may show its source rather than render it. Its START HERE marker is historical.
- Future objectives in VISION.md (study tasks, Anki, databases, analytics) are outside this guide's scope.

## Additional Objective 1 checkpoints

The supplied guide defers automatic Pomotroid theme matching to v1.3 and describes Windows startup rather than launching alongside Pomotroid. VISION.md includes both in Objective 1. After the core docking/settings/tray steps, and before calling Objective 1 complete, use these additional prompts one at a time:

### Theme matching: investigate before implementing

```text
Read VISION.md and inspect PomoBar's existing settings and appearance code.
Investigate supported, read-only ways to match the installed Pomotroid version's theme.
Do not modify Pomotroid or its database. Explain what is available, permission or
compatibility limits, and a safe fallback to manual colours. Propose one small
implementation milestone and manual checks. Do not implement until we review the plan.
```

### Launch alongside Pomotroid: investigate before implementing

```text
Read VISION.md and inspect the existing application lifecycle and startup settings.
Propose a simple, reversible way for the user to launch PomoBar alongside Pomotroid.
Distinguish this from launching PomoBar at Windows sign-in. Avoid changing Pomotroid
or enabling startup automatically. Explain supported cases, exit behaviour, and how
to test and undo it. Do not implement until we review the plan.
```

These are planned checkpoints, not features being implemented in the reliability stage.

---

## Supplied prompt library (preserved)

# PomoBar: Your first coding project

I'd approach this as a mini software development course, where you're building something you'll actually use by the end of it.

**Your goal:** Build an independent Windows application that integrates with Pomotroid, displays a horizontal progress bar above your taskbar and automatically reserves screen space.

**Your technology stack:** C#, .NET 10, WPF, Git, GitHub and Codex CLI.

## Project timeline

```visual
<!doctype html>
<html>
<head>
<style>
body{padding:12px 6px;font-family:var(--font-sans)}
.row{display:grid;grid-template-columns:30px 1fr;gap:12px;position:relative;padding-bottom:19px}
.row:not(:last-child):before{content:"";position:absolute;left:14px;top:29px;bottom:0;width:2px;background:var(--border)}
.dot{border:1px solid var(--border);background:var(--surface-secondary);border-radius:50%;height:28px;width:28px;display:grid;place-items:center;font-size:12px;font-weight:600}
.done .dot{color:var(--success);border-color:var(--success)}
.now .dot{color:var(--brand);border-color:var(--brand);background:color-mix(in srgb,var(--brand) 12%,transparent)}
.title{font-weight:600;font-size:14px;line-height:22px}
small{color:var(--muted-foreground);font-size:12px;line-height:1.5}
.phase{font-size:10px;letter-spacing:1.5px;color:var(--muted-foreground);margin:0 0 14px;font-weight:600}
.tag{display:inline-block;font-size:10px;color:var(--brand);border:1px solid var(--brand);border-radius:5px;padding:1px 6px;margin-left:5px}
.preview{border:1px solid var(--border);border-radius:10px;overflow:hidden;margin:8px 0 0}
.screen{height:72px;display:grid;place-items:center;background:var(--surface-secondary);font-size:12px;color:var(--muted-foreground)}
.bar{height:18px;background:var(--muted);position:relative;text-align:right;font:11px/18px var(--font-mono);padding-right:8px}
.fill{width:63%;background:var(--chart-5);height:100%;position:absolute;left:0}
.task{height:29px;display:flex;align-items:center;justify-content:center;gap:7px;background:var(--surface-primary);border-top:1px solid var(--border)}
.task i{width:12px;height:12px;background:var(--muted-foreground);opacity:.5;border-radius:3px}
</style>
</head>
<body>
<div class="phase">PHASE 1 · FOUNDATIONS</div>
<div class="row done"><div class="dot">✓</div><div><div class="title">01. Project setup</div><small>README, roadmap and development environment</small></div></div>
<div class="row now"><div class="dot">02</div><div><div class="title">GitHub integration <span class="tag">START HERE</span></div><small>Save your first checkpoint and publish your repository</small></div></div>
<div class="phase">PHASE 2 · MAKE IT WORK</div>
<div class="row"><div class="dot">03</div><div><div class="title">Connect to Pomotroid</div><small>Receive live timer information in your terminal</small></div></div>
<div class="row"><div class="dot">04</div><div><div class="title">Reliable timer integration</div><small>Handle pauses, breaks and disconnections</small></div></div>
<div class="row"><div class="dot">05</div><div><div class="title">First graphical application</div><small>Replace terminal output with a live progress bar</small></div></div>
<div class="phase">PHASE 3 · MAKE IT USEFUL</div>
<div class="row"><div class="dot">06</div><div><div class="title">Desktop docking</div><small>Reserve space above the Windows taskbar</small></div></div>
<div class="row"><div class="dot">07</div><div><div class="title">Visual design</div><small>Colours, animations, dimensions and typography</small></div></div>
<div class="row"><div class="dot">08</div><div><div class="title">Settings and customisation</div><small>Give users control over the appearance</small></div></div>
<div class="row"><div class="dot">09</div><div><div class="title">System tray integration</div><small>Background operation and optional startup</small></div></div>
<div class="phase">PHASE 4 · SHIP IT</div>
<div class="row"><div class="dot">10</div><div><div class="title">Testing and optimisation</div><small>Fix bugs and reduce resource usage</small></div></div>
<div class="row"><div class="dot">11</div><div><div class="title">Packaging and documentation</div><small>Build a standalone executable and polish GitHub</small></div></div>
<div class="row"><div class="dot">12</div><div><div class="title">Release v1.0.0</div><small>Publish your first independent application</small></div></div>
<div class="preview"><div class="screen">Your maximised application</div><div class="bar"><div class="fill"></div>15:45</div><div class="task"><i></i><i></i><i></i><i></i><i></i><i></i></div></div>
</body>
</html>
```

You could reasonably aim to complete this over **one to two weeks of casual evening sessions**. Don't worry about sticking to a deadline.

---

# Before you start: Teach Codex how to teach you

I'd give Codex this prompt before anything else. This establishes how you want it to behave throughout the entire project.

### Prompt 0: Establish project instructions

```text
I am a complete beginner to software development
and I am building PomoBar as a learning project.

Read my existing README.md and ROADMAP.md.

Create an AGENTS.md file in the project root
containing the following persistent instructions:

- Explain technical concepts in beginner-friendly
  language.
- Explain what you are about to implement and why.
- Work on one milestone at a time.
- Do not implement future milestones prematurely.
- Explain every new file and its purpose.
- Avoid unnecessary dependencies and complexity.
- Prefer readable, maintainable code.
- Explain new programming concepts as they appear.
- Give me manual testing instructions after every
  implementation.
- Never claim a test passed unless it was actually run.
- Do not commit, push or publish without my permission.
- Never modify Pomotroid itself.
- Preserve existing working functionality.
- Keep ROADMAP.md updated when I confirm a
  milestone is complete.

After creating this file, explain how AGENTS.md
works and how it will influence future Codex sessions.

Do not implement any application functionality yet.
```

**Why this matters:** `AGENTS.md` gives Codex persistent project instructions, meaning you won't need to explain your preferences every time you open a new session.

---

# Phase 1: Foundations

## Milestone 1: Project setup

**Status: Already completed based on what you've told me.**

You should have something resembling:

```text
PomoBar/
├── README.md
├── ROADMAP.md
├── AGENTS.md
└── .gitignore
```

You don't need application code yet.

## Milestone 2: Git and GitHub

**What you're learning:** Version control, repositories, commits and pushing.

### Prompt 2A: Prepare the repository

```text
I want to prepare my existing PomoBar project
for GitHub.

Inspect the current project and:

1. Check whether Git has been initialised.
2. Initialise a local Git repository if necessary.
3. Check that my .gitignore is appropriate for
   a C# .NET 10 WPF project.
4. Check that no sensitive information or
   unnecessary generated files will be committed.
5. Explain the current Git status.
6. Explain the difference between staging,
   committing and pushing.

Do not create a duplicate repository.
Do not publish anything yet.

Show me exactly what I should do to make
my first commit.
```

### Prompt 2B: Make your first commit

Once you're happy with the files:

```text
Create my first local Git commit containing
the project documentation, AGENTS.md and
.gitignore, provided these haven't already
been committed.

Use an appropriate descriptive commit message.

Explain each Git command you use and show me
how to inspect my commit history afterwards.
```

### Connect it to GitHub yourself

1. Press `Ctrl + Shift + P` in VS Code.
2. Search **Publish to GitHub**.
3. Sign into GitHub.
4. Name it `PomoBar`.
5. Choose private for now.
6. Open the repository online to verify it.

**Move on when:** You can see your README and roadmap on GitHub.

---

# Phase 2: Make it work

## Milestone 3: Connect to Pomotroid

This is where you're going to write your first functional application.

**What you're learning:** APIs, WebSockets, JSON, C# and communication between applications.

First, enable:

**Pomotroid → Settings → Advanced → WebSocket Server**

Leave the port as `1314`.

### Prompt 3A: Understand the integration

```text
We are starting the Pomotroid integration milestone.

Before writing any code, investigate how Pomotroid
v1.7.1 exposes its WebSocket API.

Reference:
https://github.com/Splode/pomotroid/blob/v1.7.1/src-tauri/src/websocket/mod.rs

Explain to me:

- What an API is.
- What a WebSocket is.
- What localhost means.
- What port 1314 represents.
- What JSON is.
- How PomoBar will receive information.
- What information Pomotroid provides.
- What limitations exist in this API.

Show me a simple example of the messages that
would be exchanged between the two applications.

Do not implement anything yet.
```

### Prompt 3B: Build your first working program

```text
Implement the first functional version of PomoBar.

Create a minimal C# .NET 10 console application
that connects to Pomotroid at:

ws://127.0.0.1:1314

Requirements:

- Use the built-in ClientWebSocket functionality.
- Send {"type":"getState"} once per second.
- Parse the JSON response and its payload.
- Display the current session type.
- Display remaining time in MM:SS format.
- Display whether the timer is running or paused.
- Display the current work round.
- Handle connection failures gracefully.
- Allow clean shutdown using Ctrl+C.

Do not build a graphical interface yet.
Do not introduce unnecessary external packages.

Structure the WebSocket code so it can later
be reused by a WPF application.

Explain the files you create and give me
instructions to run it myself.
```

### What you should see

```text
PomoBar v0.1

Connection: Connected
Session: Work
Remaining: 18:42
Status: Running
Round: 1/4
```

**Move on when:**

- [ ] Your terminal displays the correct time.
- [ ] The time changes every second.
- [ ] Pausing Pomotroid pauses the displayed time.
- [ ] The application exits cleanly.

Suggested commit: `Implement initial Pomotroid WebSocket connection`

---

## Milestone 4: Make the connection reliable

**What you're learning:** Error handling, asynchronous programming and application state.

### Prompt 4

```text
Our basic Pomotroid WebSocket connection is working.

I now want to make the integration reliable before
we introduce a graphical interface.

Implement:

- Automatic reconnection when Pomotroid closes
  and reopens.
- Graceful handling of Pomotroid not running
  when PomoBar starts.
- Correct handling of work sessions, short breaks
  and long breaks.
- Correct handling of pause, resume, restart
  and round changes.
- Validation of incoming messages.
- Protection against division by zero and
  invalid timer values.
- Clean cancellation and disposal of connections.
- A sensible reconnection delay to avoid wasting CPU.

Use Pomotroid as the source of truth rather than
maintaining an independent countdown.

Explain asynchronous programming, error handling
and why these changes are necessary.

Give me a manual test checklist.
```

**Move on when:** You can close Pomotroid, reopen it and watch PomoBar reconnect without restarting either application manually beyond reopening Pomotroid.

Suggested commit: `Improve connection reliability and timer state handling`

---

## Milestone 5: Build your first graphical interface

This is probably going to be the most satisfying milestone.

**What you're learning:** WPF, XAML, user interfaces and data binding.

### Prompt 5A: Create the window

```text
We have a working Pomotroid integration.

I now want to create the first graphical version
of PomoBar using WPF and .NET 10.

Reuse the existing WebSocket integration rather
than rewriting it.

Create a simple normal desktop window containing:

- A horizontal progress bar.
- Remaining time in MM:SS format.
- Current session type.
- A connection status indicator.

The progress bar should start full and shrink
towards empty as the session progresses.

Use these initial colours:

Work: #FF5C5C
Short break: #4ADE80
Long break: #60A5FA
Background: #202020

Make sure the interface updates without freezing.

Do not implement desktop docking, system tray
integration or advanced settings yet.

Explain WPF, XAML, data binding and how the
interface communicates with the WebSocket client.
```

### Prompt 5B: Refine the progress behaviour

```text
Review the current progress bar implementation.

Make sure:

- A new session starts with a full bar.
- At 50% remaining time the bar is exactly half full.
- Pausing freezes the progress.
- Restarting resets progress.
- Changing rounds changes the colour immediately.
- Disconnection does not leave misleading progress.
- The remaining time never becomes negative.

Add subtle, smooth progress transitions without
introducing timer drift or unnecessary CPU usage.

Explain the mathematics behind calculating
the progress percentage.
```

**Move on when:** You have a real desktop application with a progress bar accurately reflecting Pomotroid.

Suggested commit: `Add live WPF timer progress interface`

**You now have your first working prototype.**

---

# Phase 3: Make it useful

## Milestone 6: Dock the bar to Windows

This is the defining feature of your project and probably the most technically challenging part.

**What you're learning:** Native operating system APIs and desktop window management.

### Prompt 6A: Research and plan

```text
We are about to implement the defining feature
of PomoBar: Windows desktop docking.

I want a thin horizontal progress bar directly
above the Windows taskbar.

It must reserve desktop space so maximised
applications resize automatically instead of
being covered by an overlay.

Investigate the native Windows AppBar API,
particularly SHAppBarMessage.

Reference:
https://learn.microsoft.com/en-us/windows/win32/shell/application-desktop-toolbars

Before implementing anything:

1. Explain how the Windows AppBar API works.
2. Explain the difference between an always-on-top
   overlay and an actual reserved desktop area.
3. Explain how C# can communicate with native
   Windows APIs.
4. Identify potential problems with taskbar
   positioning, DPI scaling and multiple monitors.
5. Propose a safe implementation plan.
6. Explain how we will restore desktop space
   when the application closes.

Do not write the implementation yet.
```

### Prompt 6B: Implement docking

```text
Implement Windows AppBar docking based on
the plan we discussed.

Requirements:

- Borderless horizontal window.
- Default height of 18 device-independent pixels.
- Full available width of the primary monitor.
- Position directly above the Windows taskbar.
- Register correctly with the Windows AppBar API.
- Reserve desktop work area rather than covering
  other windows.
- Handle display resolution and DPI changes.
- Respond to Windows AppBar position notifications.
- Remove the reservation when PomoBar exits.
- Prevent duplicate instances from reserving
  multiple strips.
- Provide an obvious way to exit during testing,
  including a right-click Exit option.

Do not modify the registry or make permanent
system configuration changes.

Keep the existing timer functionality intact.

Explain how to safely test the implementation
and recover if something goes wrong.
```

### Test it yourself

- [ ] Maximise Chrome.
- [ ] Maximise VS Code.
- [ ] Minimise and restore applications.
- [ ] Pause and resume Pomotroid.
- [ ] Close PomoBar and verify the space returns.
- [ ] Reopen PomoBar and check the position.

Exclusive fullscreen applications may behave differently. Don't treat that as a blocker for your first release.

Suggested commit: `Implement native Windows AppBar desktop docking`

---

## Milestone 7: Make it look beautiful

**What you're learning:** UI design, typography and visual feedback.

### Prompt 7

```text
The core functionality of PomoBar is now working.

I want to focus exclusively on improving the
visual design.

Create a clean, minimal, modern Windows utility
with the following characteristics:

- A slim horizontal progress bar.
- No title bar, unnecessary borders or shadows.
- Smooth progress movement.
- A subtle background track.
- Small readable remaining-time text aligned right.
- Coordinated colours for work and break sessions.
- A distinguishable paused state.
- Appropriate text contrast against the progress fill.
- A subtle disconnected state.

The design should feel unobtrusive and professional,
not like a conventional desktop application.

Keep the current docking and WebSocket logic intact.

Explain your design decisions and show me which
values I can manually edit to experiment with
different appearances.
```

**Move on when:** You actually enjoy having PomoBar on your desktop while studying or working.

Suggested commit: `Refine progress bar design and visual feedback`

---

## Milestone 8: Add customisation

**What you're learning:** User preferences, configuration files and persistent storage.

### Prompt 8

```text
Implement a settings window for PomoBar accessible
through a right-click context menu.

Allow users to configure:

- Bar height between 5 and 50 pixels.
- Work session colour.
- Short break colour.
- Long break colour.
- Background colour.
- Show or hide remaining time.
- Fill or shrink progress direction.
- Top or bottom screen docking.
- Pomotroid WebSocket port.
- Hide the bar when Pomotroid is disconnected.
- Restore default settings.

Save preferences in a JSON configuration file
inside the user's LocalApplicationData directory.

Requirements:

- Settings should persist across application restarts.
- Apply appearance changes immediately where possible.
- Update the reserved desktop area when dimensions
  or visibility change.
- Validate settings and recover safely from a
  missing or corrupted configuration file.

Explain JSON serialisation and how applications
remember user preferences.

Keep the settings interface simple and consistent
with the existing design.
```

Suggested commit: `Add persistent user preferences and settings interface`

---

## Milestone 9: System tray and background operation

**What you're learning:** Application lifecycle and Windows integration.

### Prompt 9

```text
Make PomoBar behave like a proper lightweight
Windows background utility.

Implement a system tray icon with a menu containing:

- Show or hide PomoBar.
- Connection status.
- Open Settings.
- Reconnect to Pomotroid.
- Exit.

Add an optional Launch at Windows Startup setting,
disabled by default.

Requirements:

- The progress bar should not create unnecessary
  taskbar clutter.
- Hiding the bar must release reserved desktop space.
- Showing it again must restore docking.
- Exiting must clean up all resources and tray icons.
- Startup registration should be reversible and
  should not require administrator privileges.
- Do not enable startup automatically during testing.

Explain how Windows system tray applications
and startup registration work.
```

Suggested commit: `Add system tray controls and optional startup support`

---

# Phase 4: Test and release

## Milestone 10: Testing and optimisation

**What you're learning:** Debugging, automated testing and code review.

### Prompt 10A: Review the application

```text
Perform a thorough code review of the entire
PomoBar project.

Do not change anything yet.

Investigate:

- Potential bugs.
- Memory leaks.
- Unnecessary CPU usage.
- WebSocket reconnection problems.
- Incorrect timer calculations.
- Threading and UI responsiveness.
- Windows AppBar cleanup.
- DPI scaling and resolution changes.
- Settings validation.
- Unnecessary dependencies.
- Code duplication.

Categorise findings by severity and explain
each issue in beginner-friendly language.

Distinguish confirmed problems from theoretical
risks. Recommend a prioritised list of improvements.
```

### Prompt 10B: Implement tests

```text
Create an automated test project for PomoBar.

Prioritise testing:

- Remaining time calculations.
- Progress percentages.
- Work and break session handling.
- JSON message parsing.
- Unexpected or missing data.
- Settings validation.
- Connection state changes.

Keep the tests understandable for a beginner.

Run the tests and explain any failures.

Show me how to run all tests myself using
the terminal.

Also provide a separate manual testing checklist
for Windows desktop docking and graphical behaviour.
```

Once the issues are understood, ask Codex to fix them individually.

Suggested commit: `Add automated tests and improve application stability`

---

## Milestone 11: Create your executable and polish GitHub

**What you're learning:** Software distribution and technical documentation.

### Prompt 11A: Package the application

```text
Prepare PomoBar for distribution as a standalone
Windows x64 application.

Create a Release build using .NET 10.

I want a self-contained executable that does not
require users to install the .NET SDK separately.

Prefer a single-file executable where practical
and compatible with WPF.

Requirements:

- Keep debug files out of the distribution.
- Include necessary application resources.
- Set the application version to 1.0.0.
- Include appropriate product metadata.
- Explain the difference between Debug and Release.
- Explain the trade-off between self-contained
  and framework-dependent applications.
- Show me where the generated executable is stored.
- Tell me the final file size.

Do not publish anything yet.
```

### Prompt 11B: Improve your GitHub page

```text
Review the completed application and rewrite
README.md as a professional open-source project page.

Include:

- Project overview.
- The problem PomoBar solves.
- Features.
- Screenshots section with placeholders for
  screenshots I will capture myself.
- Installation instructions.
- Pomotroid WebSocket setup instructions.
- Usage instructions.
- Configuration options.
- Technology stack.
- Development setup.
- Build instructions.
- Known limitations.
- Troubleshooting.
- Future roadmap.
- Acknowledgement of Pomotroid and its developers.
- Clarification that this is an independent,
  unofficial companion application.

Do not invent features or claim compatibility
that has not been tested.

Explain available open-source licence options
before adding a licence.
```

Suggested commit: `Prepare release build and project documentation`

---

## Milestone 12: Publish your first release

**What you're learning:** Semantic versioning, Git tags and GitHub Releases.

### Prompt 12

```text
I am preparing to release PomoBar v1.0.0.

Perform a final release-readiness review.

Check:

- Git working directory status.
- Outstanding changes.
- Build success.
- Automated test results.
- Documentation accuracy.
- Version consistency.
- Accidental inclusion of personal information,
  secrets or machine-specific paths.
- Contents of the distribution package.

Generate:

1. A release checklist.
2. GitHub release notes.
3. A SHA-256 checksum for the final executable.
4. Instructions for creating a Git tag.
5. Instructions for publishing a GitHub Release.
6. Instructions for making my repository public
   when I am ready.

Do not push, tag or publish anything without
my confirmation.

Explain each step so I understand how software
releases work.
```

Once you've verified everything, you can publish your first independent software release.

---

# Your everyday Codex workflow

These are reusable prompts I'd keep coming back to throughout the project.

### When opening a new Codex session

```text
Read AGENTS.md, README.md and ROADMAP.md.

Inspect the current Git status and recent commits.

Summarise what we have completed, what currently
works, what remains unfinished and what our next
milestone should be.

Do not make changes yet.
```

### When you don't understand something

```text
Pause development for a moment.

Explain the code you just wrote as if I have
never programmed before.

Walk me through the important lines, explain
the programming concepts involved and give me
a simple analogy for how they work.

Do not change any files.
```

### When something breaks

```text
Something isn't working as expected.

Investigate the root cause before making changes.
Explain what went wrong, why it happened and
what the smallest appropriate fix would be.

Avoid rewriting unrelated working code.
After fixing it, explain how I can verify the fix.
```

### At the end of every successful milestone

```text
I have manually tested this milestone and
confirmed that it works.

Review the changes, run the relevant automated
checks and update ROADMAP.md.

If the checks pass, create a descriptive local
Git commit containing only the relevant changes.

Summarise what we completed, what I learned
and what the next milestone is.

Do not push until I ask.
```

### When you're finished for the day

```text
Review today's progress and make sure our project
documentation reflects the current state.

Check for uncommitted changes and explain them.

Give me a short summary of what we achieved,
which concepts I should understand and exactly
where I should resume next time.

Do not start any new features.
```

---

# What comes after v1.0?

Once you've finished the original project, you could continue developing it.

| Version | Potential feature |
|---|---|
| v1.1 | Multiple monitor support |
| v1.2 | Custom themes and gradients |
| v1.3 | Automatically match Pomotroid themes |
| v1.4 | Support other timer applications |
| v1.5 | Keyboard shortcuts |
| v2.0 | Optional independent timer engine |

I'd resist adding any of these until you've finished your initial release.

**Your immediate next step is Prompt 0, followed by Milestone 2.** Don't paste this entire roadmap into Codex and ask it to implement everything. Treat each prompt as a separate development session.

The goal isn't simply to get Codex to build PomoBar. It's to get to the point where you could explain to somebody else exactly how PomoBar works, why you built it the way you did, and how you would improve it.
