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

if (name == name)
{
    for (int i = 0; i < repeatCount; i++)
    {
        Console.WriteLine($"Hello, {name}!");
    }
}
