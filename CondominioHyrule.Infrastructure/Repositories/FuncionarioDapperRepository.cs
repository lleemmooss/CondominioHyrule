using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class FuncionarioDapperRepository : IFuncionarioDapperRepository
    {
        private readonly IDbConnection _dbConnection;

        public FuncionarioDapperRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public async Task<IEnumerable<Funcionario>> GetAllFuncionarios()
        {
            string query = "SELECT * FROM public.\"funcionarios\"";
            return await _dbConnection.QueryAsync<Funcionario>(query);
        }

        public async Task<Funcionario> GetFuncionarioById(Guid id)
        {
            string query = "SELECT * FROM public.\"funcionarios\" WHERE \"Id\" = @Id";
            return await _dbConnection.QueryFirstOrDefaultAsync<Funcionario>(query, new { Id = id });
        }

        public async Task<IEnumerable<Funcionario>> GetFuncionariosByName(string name)
        {
            string query = "SELECT * FROM public.\"funcionarios\" WHERE \"Nome\" ILIKE @Name";
            return await _dbConnection.QueryAsync<Funcionario>(query, new { Name = $"%{name}%" });
        }

    }
}
