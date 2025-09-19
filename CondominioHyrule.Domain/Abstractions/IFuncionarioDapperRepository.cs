using CondominioHyrule.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IFuncionarioDapperRepository
    {
        Task<IEnumerable<Funcionario>> GetAllFuncionarios();
        Task<Funcionario> GetFuncionarioById(Guid id);
        Task<IEnumerable<Funcionario>> GetFuncionariosByName(string name);
    }
}
