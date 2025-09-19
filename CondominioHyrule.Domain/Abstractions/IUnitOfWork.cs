using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Domain.Abstractions
{
    public interface IUnitOfWork
    {
        IFuncionarioRepository? FuncionarioRepository { get; }
        IApartamentoRepository? ApartamentoRepository { get; }
        ICondominioRepository? CondominioRepository { get; }
        ITorreRepository? TorreRepository { get; }
        IMoradorRepository? MoradorRepository { get; }
        IMedicaoRepository? MedicaoRepository { get; }
        IGasometroRepository? GasometroRepository { get; }
        IFuncionarioDapperRepository? FuncionarioDapperRepository { get; }
        ICondominioDapperRepository? CondominioDapperRepository { get; }
        ITorreDapperRepository? TorreDapperRepository { get; }
        IApartamentoDapperRepository? ApartamentoDapperRepository { get; }
        IGasometroDapperRepository? GasometroDapperRepository { get; }
        IMoradorDapperRepository? MoradorDapperRepository { get; }
        IMedicaoDapperRepository? MedicaoDapperRepository { get; }
        Task CommitAsync();
    }
}
