using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MotoLube.Domain.Repositories;
using MotoLube.Persistence.Abstractions;
using MotoLube.Persistence.Repositories;
using SharedKernel.UnitOfWork;

namespace MotoLube.Persistence;

public static class DependencyInjection
{
    internal const string ConnectionStringName = "DefaultConnection";

    extension(IServiceCollection services)
    {
        public IServiceCollection AddPersistence() =>
            services
                .AddDbContext<AppDbContext>((sp, options) =>
                {
                    IConfiguration config = sp.GetRequiredService<IConfiguration>();
                    string? connectionString = config.GetConnectionString(ConnectionStringName);
                    options.UseNpgsql(connectionString);
                })
                .AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>())
                .AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>())
                .AddRepositories();

        internal IServiceCollection AddRepositories() =>
            services
                .AddScoped(typeof(IRepository<,>), typeof(Repository<,>))
                .AddScoped<IProductRepository, ProductRepository>()
                .AddScoped<IOutboundRepository, OutboundRepository>()
                .AddScoped<IInboundRepository, InboundRepository>()
                .AddScoped<ICustomerRepository, CustomerRepository>()
                .AddScoped<ISupplierRepository, SupplierRepository>();
    }
}