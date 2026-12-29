using System.Reflection;

namespace Pityker.ArchitectureTests;

internal static class PitykerAssemblies
{
    public static readonly Assembly Domain = Assembly.Load("Pityker.Domain");
    public static readonly Assembly Application = Assembly.Load("Pityker.Application");
    public static readonly Assembly Ui = Assembly.Load("Pityker.Ui");
    public static readonly Assembly Desktop = Assembly.Load("Pityker.Desktop");
}
