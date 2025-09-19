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
    public class CondominioDapperRepository : ICondominioDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public CondominioDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Condominio>> GetAllCondominios()
        {
            string query = "SELECT * FROM public.\"condominios\"";
            return await _dbConnection.QueryAsync<Condominio>(query);
        }

        public async Task<Condominio> GetCondominioById(Guid id)
        {
            string query = "SELECT * FROM public.\"condominios\" WHERE \"Id\" = @Id";
            return await _dbConnection.QueryFirstOrDefaultAsync<Condominio>(query, new { Id = id });
        }

        public async Task<IEnumerable<Condominio>> GetCondominiosByName(string name)
        {
            string query = "SELECT * FROM public.\"condominios\" WHERE \"Nome\" ILIKE @Name";
            return await _dbConnection.QueryAsync<Condominio>(query, new { Name = $"%{name}%" });
        }

    }
}

