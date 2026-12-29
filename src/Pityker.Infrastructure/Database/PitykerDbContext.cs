using Microsoft.EntityFrameworkCore;

namespace Pityker.Infrastructure.Database;

/// <summary>База приложения. Настройки таблиц берутся из классов <c>IEntityTypeConfiguration</c> этой сборки.</summary>
public sealed class PitykerDbContext(DbContextOptions<PitykerDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PitykerDbContext).Assembly);
    }
}
