using Serilog;

Log.Logger = new LoggerConfiguration().CreateLogger();

string name = args.Length > 0 ? args[0] : "World";
int repeatCount = 1;

if (args.Length > 1)
{
    try
    {
        repeatCount = int.Parse(args[1]);
    }
    catch (FormatException)
    {
    }
}

string unusedGreeting = $"Hello, {name}!";

// These Serilog calls are reported only when Serilog.dll is available to the analysis.
Log.Information($"Greeting {name}");                                              // S2629
Log.Information("Greeting {Name} with repeat count {Name}", name, repeatCount);   // S6677

if (name == name)
{
    for (int i = 0; i < repeatCount; i++)
    {
        Console.WriteLine($"Hello, {name}!");
    }
}

Log.CloseAndFlush();
