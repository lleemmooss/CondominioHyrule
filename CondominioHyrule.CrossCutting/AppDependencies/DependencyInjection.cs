using CondominioHyrule.Infrastructure.Context;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Infrastructure.Repositories;
using MediatR;


namespace CondominioHyrule.CrossCutting.AppDependencies
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext com PostgreSQL
            services.AddDbContext<CondominioDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
            services.AddScoped<ICondominioRepository, CondominioRepository>();
            services.AddScoped<IApartamentoRepository, ApartamentoRepository>();
            services.AddScoped<IMoradorRepository, MoradorRepository>();
            services.AddScoped<ITorreRepository, TorreRepository>();
            services.AddScoped<IMedicaoRepository, MedicaoRepository>();
            services.AddScoped<IGasometroRepository, GasometroRepository>();
            services.AddScoped<IFuncionarioDapperRepository, FuncionarioDapperRepository>();
            services.AddScoped<ICondominioDapperRepository, CondominioDapperRepository>();
            services.AddScoped<ITorreDapperRepository, TorreDapperRepository>();
            services.AddScoped<IApartamentoDapperRepository, ApartamentoDapperRepository>();
            services.AddScoped<IGasometroDapperRepository, GasometroDapperRepository>();
            services.AddScoped<IMoradorDapperRepository, MoradorDapperRepository>();
            services.AddScoped<IMedicaoDapperRepository, MedicaoDapperRepository>();
            services.AddScoped<IConsumoDapperRepository, ConsumoDapperRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // MediatR - registra todos os Handlers do projeto Application
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssemblies(typeof(CreateFuncionarioCommand).Assembly));

            // Conexão bruta (para uso com Dapper)
            services.AddSingleton<IDbConnection>(provider =>
            {
                var postgreSqlConnection = configuration.GetConnectionString("DefaultConnection");
                var connection = new NpgsqlConnection(postgreSqlConnection);
                connection.Open();
                return connection;
            });

            return services;
        }
    }
}
