using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IFuncionarioRepository
    {
        Task<IEnumerable<Funcionario>> GetAllFuncionarios();

        Task<Funcionario> GetFuncionario(Guid funcionarioId);

        Task<Funcionario> AddFuncionario(Funcionario funcionario);

        Task<Funcionario> UpdateFuncionario(Funcionario funcionario);

        Task<Funcionario> DeleteFuncionario(Guid funcionarioId);

        Task<Funcionario> GetFuncionarioByUsername(string username);
    }
}
