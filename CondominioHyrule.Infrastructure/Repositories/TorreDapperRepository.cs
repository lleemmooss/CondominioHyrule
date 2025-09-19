using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using System.Threading.Tasks;
using CondominioHyrule.Domain.Abstractions;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class TorreDapperRepository : ITorreDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public TorreDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Torre>> GetAllTorres()
        {
            string query = @"
        SELECT 
            t.""Id"", t.""Identificacao"", t.""CondominioId"",
            c.""Id"", c.""Nome"", c.""Endereco"", 
            c.""Cep"", c.""Bairro"", c.""Cidade"", c.""Uf""
        FROM public.""torres"" t
        INNER JOIN public.""condominios"" c ON t.""CondominioId"" = c.""Id""
    ";

            var result = await _dbConnection.QueryAsync<Torre, Condominio, Torre>(
                query,
                (torre, condominio) =>
                {
                    torre.Condominio = condominio;
                    return torre;
                },
                splitOn: "Id"
            );

            return result;
        }

        public async Task<Torre> GetTorreById(Guid id)
        {
            string query = @"
        SELECT 
            t.""Id"", t.""Identificacao"", t.""CondominioId"",
            c.""Id"", c.""Nome"", c.""Endereco"", 
            c.""Cep"", c.""Bairro"", c.""Cidade"", c.""Uf""
        FROM public.""torres"" t
        INNER JOIN public.""condominios"" c ON t.""CondominioId"" = c.""Id""
        WHERE t.""Id"" = @Id
    ";

            var result = await _dbConnection.QueryAsync<Torre, Condominio, Torre>(
                query,
                (torre, condominio) =>
                {
                    torre.Condominio = condominio;
                    return torre;
                },
                new { Id = id },
                splitOn: "Id"
            );

            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<Torre>> GetTorresByName(string identificacao)
        {
            string query = @"
        SELECT 
            t.""Id"", t.""Identificacao"", t.""CondominioId"",
            c.""Id"", c.""Nome"", c.""Endereco"", 
            c.""Cep"", c.""Bairro"", c.""Cidade"", c.""Uf""
        FROM public.""torres"" t
        INNER JOIN public.""condominios"" c ON t.""CondominioId"" = c.""Id""
        WHERE t.""Identificacao"" ILIKE @Identificacao
    ";

            var result = await _dbConnection.QueryAsync<Torre, Condominio, Torre>(
                query,
                (torre, condominio) =>
                {
                    torre.Condominio = condominio;
                    return torre;
                },
                new { Identificacao = $"%{identificacao}%" },
                splitOn: "Id"
            );

            return result;
        }

    }
}
