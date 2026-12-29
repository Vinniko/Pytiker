using System.Reflection;

namespace Pityker.Application;

/// <summary>Сборка, в которой лежат команды, запросы и их обработчики.</summary>
public static class ApplicationAssembly
{
    public static Assembly Instance => typeof(ApplicationAssembly).Assembly;
}
