using System.Reflection;

public static class VersionCommand
{
    public static void Execute()
    {
        string? version = Assembly
            .GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion;

        Console.WriteLine(version ?? "unknown");
    } 
}