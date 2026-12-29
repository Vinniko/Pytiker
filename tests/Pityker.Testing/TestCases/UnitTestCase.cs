using Xunit;

namespace Pityker.Testing.TestCases;

/// <summary>Тест одного класса, все зависимости замоканы.</summary>
public abstract class UnitTestCase
{
    /// <summary>Отменяется, когда останавливают прогон тестов.</summary>
    protected static CancellationToken CancellationToken => TestContext.Current.CancellationToken;
}
