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
    public class MoradorDapperRepository : IMoradorDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public MoradorDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Morador>> GetAllMoradores()
        {
            string query = "SELECT * FROM public.\"moradores\"";
            return await _dbConnection.QueryAsync<Morador>(query);
        }

        public async Task<Morador> GetMoradorById(Guid id)
        {
            string query = "SELECT * FROM public.\"moradores\" WHERE \"Id\" = @Id";
            return await _dbConnection.QueryFirstOrDefaultAsync<Morador>(query, new { Id = id });
        }

        public async Task<IEnumerable<Morador>> GetMoradoresByName(string name)
        {
            string query = "SELECT * FROM public.\"moradores\" WHERE \"Nome\" ILIKE @Name";
            return await _dbConnection.QueryAsync<Morador>(query, new { Name = $"%{name}%" });
        }
    }
}
