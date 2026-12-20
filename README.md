# Work Pro Planner

A free, offline planner for Windows, built for working professionals who juggle meetings, recurring duties, team 1:1s and their own wellbeing.

> **Status:** early development, aiming for a first release (v0.1) in January 2027.

## Features

| Feature | Status |
| --- | --- |
| Daily planner with a **Recharge** section for personal tasks | In progress |
| Weekly planner (Mon–Fri, Mon–Sat or custom work week) | Planned |
| Monthly planner with public holidays (India, US and ~25 more countries) | Planned |
| Recurring tasks (daily, work days, weekly, monthly, quarterly) | Logic done, UI planned |
| 1:1s: people, cadence, talking points, meeting notes | Planned |
| Audit checklists you can reuse and tick through | Planned |
| Wellbeing reminders: drink water, stand up, rest your eyes, 1-minute meditation | Planned |
| Search, light/dark theme, export to PDF | Planned |

Your data never leaves your PC. Everything is stored in a single SQLite file at
`%LOCALAPPDATA%\WorkProPlanner\planner.db`, so backing up is one file copy. No account, no cloud.

## Download

Until the first release, each build of `main` produces a ready-to-run app:
open the [Actions tab](../../actions/workflows/build.yml), pick the latest green run, and download **WorkProPlanner-win-x64**.
Unzip it and run `WorkProPlanner.exe`. Requires Windows 10 (1809) or later.

## Build from source

Requirements: Windows 10/11, the [.NET 10 SDK](https://dotnet.microsoft.com/download), and optionally Visual Studio 2022 or later with the *WinUI application development* workload.

```powershell
git clone https://github.com/proman2212/work-pro-planner
cd work-pro-planner
dotnet test tests/Planner.Tests
dotnet run --project src/Planner.App -p:Platform=x64
```

## Project layout

```
src/Planner.App/     WinUI 3 app (pages and windows)
src/Planner.Core/    models, recurrence rules, work-week logic
src/Planner.Data/    SQLite storage via Entity Framework Core
tests/Planner.Tests/ unit tests
```

## Tech

C# on .NET 10, WinUI 3 (Windows App SDK), CommunityToolkit.Mvvm, Entity Framework Core with SQLite, xUnit.

## License

[MIT](LICENSE)
