# Microsoft Agent Framework: C# lessons

Thirteen short, hands-on lessons on Microsoft Agent Framework in C#, each with an HTML page and a runnable project.

- `lessons/`: lesson pages with quizzes (open in a browser)
- `src/`: one project per lesson
- `reference/`: glossary and cheat sheets
- `learning-records/`, `MISSION.md`, `NOTES.md`, `RESOURCES.md`: learning notes and sources

## Setup

No credentials are stored here. The samples authenticate with your Azure CLI login.

1. Run `az login`.
2. In the lesson's `Properties` folder, copy `launchSettings.template.json` to `launchSettings.json`, then set your endpoint and deployment name. To create all of them at once (PowerShell; overwrites existing files):

   ```powershell
   Get-ChildItem src -Recurse -Filter launchSettings.template.json |
     ForEach-Object { Copy-Item $_.FullName (Join-Path $_.DirectoryName launchSettings.json) }
   ```

3. Run a lesson:

   ```powershell
   dotnet run --project src/0001-first-agent
   ```

`launchSettings.json` is git-ignored so real endpoints stay local.
