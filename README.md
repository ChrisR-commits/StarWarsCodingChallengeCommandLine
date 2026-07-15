# StarWarsCodingChallengeCommandLine

Minimal .NET 10 console-app starter for an interview coding challenge.

## What's included
- **`src/StarWarsCodingChallengeCommandLine.App`** — .NET 10 console app
  - `Microsoft.Extensions.Hosting` bootstrap (`Host.CreateApplicationBuilder`) → gives you
    DI, configuration, and logging out of the box.
  - `Extensions/ServiceCollectionExtensions.AddApplicationServices()` — central DI wire-up.
  - `AppRunner` — the real entry point. Constructed via DI so it can be unit tested directly.
  - Sample `IGreeter` + `Greeter` service to demonstrate the interface-registration pattern.
- **`tests/StarWarsCodingChallengeCommandLine.App.Tests`** — xUnit test project
  - Unit tests for `Greeter`
  - Unit tests for `AppRunner` (writes captured via `StringWriter`)

## Layout
```
StarWarsCodingChallengeCommandLine.slnx
src/
  StarWarsCodingChallengeCommandLine.App/
    Extensions/ServiceCollectionExtensions.cs    <-- add DI registrations here
    Models/ServiceInfo.cs
    Services/IGreeter.cs
    Services/Greeter.cs
    AppRunner.cs                                 <-- put your real logic here
    Program.cs
tests/
  StarWarsCodingChallengeCommandLine.App.Tests/
    AppRunnerTests.cs
    Services/GreeterTests.cs
```

## Run
```powershell
dotnet run --project src/StarWarsCodingChallengeCommandLine.App
dotnet run --project src/StarWarsCodingChallengeCommandLine.App -- Chris
```
In VS Code, press **F5** to launch — the "Launch CLI (with args)" configuration will
prompt you for an argument.

## Test
```powershell
dotnet test
```

## Where to add things
- **New service** → add an interface + implementation under `Services/`, then register it in
  `Extensions/ServiceCollectionExtensions.AddApplicationServices()`.
- **New workflow** → wire it into `AppRunner` (or create additional runner classes and
  register them in DI).
- **New model / DTO** → drop it in `Models/`.
- **New test** → add under `tests/StarWarsCodingChallengeCommandLine.App.Tests/`.

## Config & environment
`Host.CreateApplicationBuilder` already reads `appsettings.json`, `appsettings.{Environment}.json`,
environment variables, and command-line args. Add an `appsettings.json` to the app project
when you need configuration; access it via `IConfiguration` / `IOptions<T>` from DI.
