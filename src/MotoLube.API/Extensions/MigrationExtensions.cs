using Microsoft.EntityFrameworkCore;
using MotoLube.Persistence;

namespace MotoLube.API.Extensions;

internal static class MigrationExtensions
{
    extension(IHost app)
    {
        internal void ApplyMigrations()
        {
            using IServiceScope scope = app.Services.CreateScope();
            AppDbContext context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Database.Migrate();
        }
    }
}
