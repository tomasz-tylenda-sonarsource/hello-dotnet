# Hello Sonar

A small C# command-line app for trying SonarQube analysis. The findings in
`Program.cs` are intentional.

## Build and run on macOS

Install the .NET 10 SDK if needed (for example, `brew install dotnet`), then run:

```sh
dotnet build
dotnet run --
dotnet run -- Ada 3
```

The default output is `Hello, World!`. The last command prints `Hello, Ada!`
three times. The second argument is an optional repeat count.

## Intentional SonarQube findings

- Empty `catch` block: **S108**. An invalid repeat count is silently ignored.
- Unused local variable `unusedGreeting`: **S1481**.
- Comparing `name` with itself: **S1764**. The condition is always true.
- Interpolated string passed as a Serilog message template: **S2629**.
- Placeholder `{Name}` used twice in one Serilog message template: **S6677**.
- Synchronous `Log.CloseAndFlush()` where an async variant exists: **S6966**.

The three Serilog findings depend on the `Serilog` NuGet package. The analyzer
needs `Serilog.dll` to recognize the logging calls. If the package cannot be
resolved, those three findings disappear and the compiler reports errors such as
`CS0246` for the missing `Serilog` namespace. The other findings are reported
either way.

The .NET compiler may also report warnings for the unused variable and
self-comparison. These are expected for this sample; the build should succeed.

## Analyze with SonarQube

With a SonarQube server running and a project token available, install the
.NET scanner and run a scan from this directory:

```sh
dotnet tool install --global dotnet-sonarscanner
export SONAR_TOKEN='your-project-token'
dotnet sonarscanner begin /k:"hello-dotnet" /d:sonar.host.url="http://localhost:9000" /d:sonar.token="$SONAR_TOKEN"
dotnet build --no-incremental
dotnet sonarscanner end /d:sonar.token="$SONAR_TOKEN"
```

Change the project key and server URL to match your SonarQube setup. If the
scanner command is unavailable after installation, add `$HOME/.dotnet/tools`
to your `PATH`.
