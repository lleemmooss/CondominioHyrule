using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;
using System.Threading.Tasks;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class ApartamentoDapperRepository : IApartamentoDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public ApartamentoDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Apartamento>> GetAllApartamentos()
        {
            string query = @"
        SELECT 
            a.""Id"", a.""CondominioId"", a.""TorreId"", a.""Numero"", 
            c.""Id"" AS CondominioIdSplit, c.""Id"", c.""Nome"", c.""Endereco"", 
            c.""Cep"", c.""Bairro"", c.""Cidade"", c.""Uf"",
            t.""Id"" AS TorreIdSplit, t.""Id"", t.""Identificacao""
        FROM public.""apartamentos"" a
        INNER JOIN public.""condominios"" c ON c.""Id"" = a.""CondominioId""
        INNER JOIN public.""torres"" t ON t.""Id"" = a.""TorreId""
    ";

            var result = await _dbConnection.QueryAsync<Apartamento, Condominio, Torre, Apartamento>(
                query,
                (apartamento, condominio, torre) =>
                {
                    apartamento.Condominio = condominio;
                    apartamento.Torre = torre;
                    return apartamento;
                },
                splitOn: "CondominioIdSplit,TorreIdSplit"
            );

            return result;
        }


        public async Task<Apartamento> GetApartamentoById(Guid id)
        {
            string query = @"
        SELECT 
            a.""Id"", a.""CondominioId"", a.""TorreId"", a.""Numero"", 
            c.""Id"" AS CondominioIdSplit, c.""Id"", c.""Nome"", c.""Endereco"", 
            c.""Cep"", c.""Bairro"", c.""Cidade"", c.""Uf"",
            t.""Id"" AS TorreIdSplit, t.""Id"", t.""Identificacao""
        FROM public.""apartamentos"" a
        INNER JOIN public.""condominios"" c ON c.""Id"" = a.""CondominioId""
        INNER JOIN public.""torres"" t ON t.""Id"" = a.""TorreId""
        WHERE a.""Id"" = @Id
    ";

            var result = await _dbConnection.QueryAsync<Apartamento, Condominio, Torre, Apartamento>(
                query,
                (apartamento, condominio, torre) =>
                {
                    apartamento.Condominio = condominio;
                    apartamento.Torre = torre;
                    return apartamento;
                },
                new { Id = id },
                splitOn: "CondominioIdSplit,TorreIdSplit"
            );

            return result.FirstOrDefault();
        }



    }
}

