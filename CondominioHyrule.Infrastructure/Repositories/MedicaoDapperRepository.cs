using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CondominioHyrule.Domain.Abstractions;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class MedicaoDapperRepository : IMedicaoDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public MedicaoDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Medicao>> GetAllMedicoes()
        {
            string query = "SELECT * FROM public.\"medicoes\"";
            return await _dbConnection.QueryAsync<Medicao>(query);
        }

        public async Task<Medicao> GetMedicaoById(Guid id)
        {
            string query = "SELECT * FROM public.\"medicoes\" WHERE \"Id\" = @Id";
            return await _dbConnection.QueryFirstOrDefaultAsync<Medicao>(query, new { Id = id });
        }

        public async Task<IEnumerable<Medicao>> GetMedicoesByName(string name)
        {
            string query = "SELECT * FROM public.\"medicoes\" WHERE \"Nome\" ILIKE @Name";
            return await _dbConnection.QueryAsync<Medicao>(query, new { Name = $"%{name}%" });
        }

        // 🔹 1) Medições por Apartamento
        public async Task<IEnumerable<Medicao>> GetMedicoesByApartamento(Guid apartamentoId)
        {
            string query = @"
        SELECT m.*
        FROM public.""medicoes"" m
        INNER JOIN public.""gasometros"" g ON m.""GasometroId"" = g.""Id""
        INNER JOIN public.""apartamentos"" a ON g.""ApartamentoId"" = a.""Id""
        WHERE a.""Id"" = @ApartamentoId";

            return await _dbConnection.QueryAsync<Medicao>(query, new { ApartamentoId = apartamentoId });
        }

        // 🔹 2) Medições por Torre
        public async Task<IEnumerable<Medicao>> GetMedicoesByTorre(Guid torreId)
        {
            string query = @"
        SELECT m.*
        FROM public.""medicoes"" m
        INNER JOIN public.""gasometros"" g ON m.""GasometroId"" = g.""Id""
        INNER JOIN public.""apartamentos"" a ON g.""ApartamentoId"" = a.""Id""
        INNER JOIN public.""torres"" t ON a.""TorreId"" = t.""Id""
        WHERE t.""Id"" = @TorreId";

            return await _dbConnection.QueryAsync<Medicao>(query, new { TorreId = torreId });
        }

        // 🔹 3) Medições por Condomínio
        public async Task<IEnumerable<Medicao>> GetMedicoesByCondominio(Guid condominioId)
        {
            string query = @"
        SELECT m.*
        FROM public.""medicoes"" m
        INNER JOIN public.""gasometros"" g ON m.""GasometroId"" = g.""Id""
        INNER JOIN public.""apartamentos"" a ON g.""ApartamentoId"" = a.""Id""
        INNER JOIN public.""torres"" t ON a.""TorreId"" = t.""Id""
        INNER JOIN public.""condominios"" c ON t.""CondominioId"" = c.""Id""
        WHERE c.""Id"" = @CondominioId";

            return await _dbConnection.QueryAsync<Medicao>(query, new { CondominioId = condominioId });
        }

    }
}
