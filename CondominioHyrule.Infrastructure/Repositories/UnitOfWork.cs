using Microsoft.EntityFrameworkCore;
using CondominioHyrule.Domain.Abstractions;
using CondominioHyrule.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        public IFuncionarioRepository? _funcionarioRepository;
        public ICondominioRepository? _condominioRepository;
        public IApartamentoRepository? _apartamentoRepository;
        public IMoradorRepository? _moradorRepository;
        public ITorreRepository? _torreRepository;
        public IMedicaoRepository? _medicaoRepository;
        public IGasometroRepository? _gasometroRepository;
        public IFuncionarioDapperRepository? _funcionarioDapperRepository;
        public ICondominioDapperRepository? _condominioDapperRepository;
        public ITorreDapperRepository? _torreDapperRepository;
        public IApartamentoDapperRepository? _apartamentoDapperRepository;
        public IGasometroDapperRepository? _gasometroDapperRepository;
        public IMoradorDapperRepository? _moradorDapperRepository;
        public IMedicaoDapperRepository? _medicaoDapperRepository;


        private readonly CondominioDbContext _condominioDbContext;
        private readonly IDbConnection _dbConnection;

        public UnitOfWork(CondominioDbContext condominioDbContext)
        {
            _condominioDbContext = condominioDbContext;
        }

        public IFuncionarioRepository FuncionarioRepository
        {
            get
            {
                return _funcionarioRepository = _funcionarioRepository ?? new FuncionarioRepository(_condominioDbContext);
            }
        }

        public ICondominioRepository CondominioRepository
        {
            get
            {
                return _condominioRepository = _condominioRepository ?? new CondominioRepository(_condominioDbContext);
            }
        }

        public IApartamentoRepository ApartamentoRepository
        {
            get
            {
                return _apartamentoRepository = _apartamentoRepository ?? new ApartamentoRepository(_condominioDbContext);
            }
        }

        public IMoradorRepository MoradorRepository
        {
            get
            {
                return _moradorRepository = _moradorRepository ?? new MoradorRepository(_condominioDbContext);
            }
        }

        public ITorreRepository TorreRepository
        {
            get
            {
                return _torreRepository = _torreRepository ?? new TorreRepository(_condominioDbContext);
            }
        }

        public IMedicaoRepository MedicaoRepository
        {
            get
            {
                return _medicaoRepository = _medicaoRepository ?? new MedicaoRepository(_condominioDbContext);
            }
        }

        public IGasometroRepository GasometroRepository
        {
            get
            {
                return _gasometroRepository = _gasometroRepository ?? new GasometroRepository(_condominioDbContext);
            }
        }

        public IFuncionarioDapperRepository FuncionarioDapperRepository
        {
            get
            {
                return _funcionarioDapperRepository = _funcionarioDapperRepository ?? new FuncionarioDapperRepository(_dbConnection);
            }
        }

        public ICondominioDapperRepository CondominioDapperRepository
        {
            get
            {
                return _condominioDapperRepository = _condominioDapperRepository ?? new CondominioDapperRepository(_dbConnection);
            }
        }

        public ITorreDapperRepository TorreDapperRepository
        {
            get
            {
                return _torreDapperRepository = _torreDapperRepository ?? new TorreDapperRepository(_dbConnection);
            }
        }

        public IApartamentoDapperRepository ApartamentoDapperRepository
        {
            get
            {
                return _apartamentoDapperRepository = _apartamentoDapperRepository ?? new ApartamentoDapperRepository(_dbConnection);
            }
        }

        public IGasometroDapperRepository GasometroDapperRepository
        {
            get
            {
                return _gasometroDapperRepository = _gasometroDapperRepository ?? new GasometroDapperRepository(_dbConnection);
            }
        }

        public IMoradorDapperRepository MoradorDapperRepository
        {
            get
            {
                return _moradorDapperRepository = _moradorDapperRepository ?? new MoradorDapperRepository(_dbConnection);
            }
        }

        public IMedicaoDapperRepository MedicaoDapperRepository
        {
            get
            {
                return _medicaoDapperRepository = _medicaoDapperRepository ?? new MedicaoDapperRepository(_dbConnection);
            }
        }
        public async Task CommitAsync()
        {
            await _condominioDbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            _condominioDbContext.Dispose();
        }
    }
}