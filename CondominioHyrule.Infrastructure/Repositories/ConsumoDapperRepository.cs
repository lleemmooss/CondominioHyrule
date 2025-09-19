using CondominioHyrule.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class ConsumoDapperRepository : IConsumoDapperRepository
        {
            private readonly IDbConnection _dbConnection;

            public ConsumoDapperRepository(IDbConnection dbConnection)
            {
                _dbConnection = dbConnection;
            }

            // 🔹 Consumo total por Apartamento
            public async Task<decimal> GetConsumoByApartamento(Guid apartamentoId, DateTime dataInicio, DateTime dataFim)
            {
                string query = @"
                SELECT COALESCE(SUM(m.""ValorConsumo""), 0)
                FROM public.""medicoes"" m
                INNER JOIN public.""gasometros"" g ON m.""GasometroId"" = g.""Id""
                INNER JOIN public.""apartamentos"" a ON g.""ApartamentoId"" = a.""Id""
                WHERE a.""Id"" = @ApartamentoId
                AND m.""DataMedicao"" BETWEEN @DataInicio AND @DataFim";

                return await _dbConnection.ExecuteScalarAsync<decimal>(query, new { ApartamentoId = apartamentoId, DataInicio = dataInicio, DataFim = dataFim });
            }

            // 🔹 Consumo total por Torre
            public async Task<decimal> GetConsumoByTorre(Guid torreId, DateTime dataInicio, DateTime dataFim)
            {
                string query = @"
                SELECT COALESCE(SUM(m.""ValorConsumo""), 0)
                FROM public.""medicoes"" m
                INNER JOIN public.""gasometros"" g ON m.""GasometroId"" = g.""Id""
                INNER JOIN public.""apartamentos"" a ON g.""ApartamentoId"" = a.""Id""
                INNER JOIN public.""torres"" t ON a.""TorreId"" = t.""Id""
                WHERE t.""Id"" = @TorreId
                AND m.""DataMedicao"" BETWEEN @DataInicio AND @DataFim";

                return await _dbConnection.ExecuteScalarAsync<decimal>(query, new { TorreId = torreId, DataInicio = dataInicio, DataFim = dataFim });
            }

            // 🔹 Consumo total por Condomínio
            public async Task<decimal> GetConsumoByCondominio(Guid condominioId, DateTime dataInicio, DateTime dataFim)
            {
                string query = @"
                SELECT COALESCE(SUM(m.""ValorConsumo""), 0)
                FROM public.""medicoes"" m
                INNER JOIN public.""gasometros"" g ON m.""GasometroId"" = g.""Id""
                INNER JOIN public.""apartamentos"" a ON g.""ApartamentoId"" = a.""Id""
                INNER JOIN public.""torres"" t ON a.""TorreId"" = t.""Id""
                INNER JOIN public.""condominios"" c ON t.""CondominioId"" = c.""Id""
                WHERE c.""Id"" = @CondominioId
                AND m.""DataMedicao"" BETWEEN @DataInicio AND @DataFim";

                return await _dbConnection.ExecuteScalarAsync<decimal>(query, new { CondominioId = condominioId, DataInicio = dataInicio, DataFim = dataFim });
            }
        }
    }

