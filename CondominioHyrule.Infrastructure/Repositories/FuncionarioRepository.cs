using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;



namespace CondominioHyrule.Infrastructure.Repositories
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        protected readonly CondominioDbContext _condominioDbContext;

        public FuncionarioRepository(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }
        public async Task<Funcionario> AddFuncionario(Funcionario funcionario)
        {
            if (funcionario == null)
                throw new InvalidOperationException();
            await _condominioDbContext.AddAsync(funcionario);
            return funcionario;
        }

        public async Task<Funcionario> DeleteFuncionario(Guid funcionarioId)
        {
            var funcionario = await _condominioDbContext.funcionarios.FindAsync(funcionarioId);
            if (funcionario == null)
                throw new InvalidOperationException();
            _condominioDbContext.Remove(funcionario);
            return funcionario;
        }

        public async Task<Funcionario> GetFuncionario(Guid funcionarioId)
        {
            var funcionario = await _condominioDbContext.funcionarios.FindAsync(funcionarioId);
            if (funcionario == null)
                throw new InvalidOperationException();
            _condominioDbContext.funcionarios.FindAsync(funcionarioId);
            return funcionario;
        }

        public async Task<IEnumerable<Funcionario>> GetAllFuncionarios()
        {
            var funcionarioList = await _condominioDbContext.funcionarios.ToListAsync();
            return funcionarioList ?? Enumerable.Empty<Funcionario>();
        }

        public async Task<Funcionario> UpdateFuncionario(Funcionario funcionario)
        {
            if (funcionario == null)
                throw new InvalidOperationException();
            _condominioDbContext.funcionarios.Update(funcionario);
            return funcionario;
        }

        public async Task<Funcionario> GetFuncionarioByUsername(string username)
        {
            return await _condominioDbContext.funcionarios.FirstOrDefaultAsync(f => f.Username == username);
        }
    }
}

