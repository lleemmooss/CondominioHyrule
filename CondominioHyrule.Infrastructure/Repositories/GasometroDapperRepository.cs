using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;
using System.Threading.Tasks;
using CondominioHyrule.Domain.Abstractions;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class GasometroDapperRepository : IGasometroDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public GasometroDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Gasometro>> GetAllGasometros()
        {
            string query = "SELECT * FROM public.\"gasometros\"";
            return await _dbConnection.QueryAsync<Gasometro>(query);
        }

        public async Task<Gasometro> GetGasometroById(Guid id)
        {
            string query = "SELECT * FROM public.\"gasometros\" WHERE \"Id\" = @Id";
            return await _dbConnection.QueryFirstOrDefaultAsync<Gasometro>(query, new { Id = id });
        }

        public async Task<IEnumerable<Gasometro>> GetGasometrosByName(string name)
        {
            string query = "SELECT * FROM public.\"gasometros\" WHERE \"Nome\" ILIKE @Name";
            return await _dbConnection.QueryAsync<Gasometro>(query, new { Name = $"%{name}%" });
        }
    }
}
