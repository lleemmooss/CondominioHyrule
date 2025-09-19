using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Infrastructure.EntityConfiguration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;


namespace CondominioHyrule.Infrastructure.Context
{
    public class CondominioDbContext : DbContext
    {
        public CondominioDbContext(DbContextOptions<CondominioDbContext> options) : base(options)
        {
        }
        public DbSet<Apartamento> apartamentos { get; set; }
        public DbSet<Condominio> condominios { get; set; }
        public DbSet<Funcionario> funcionarios { get; set; }
        public DbSet<Gasometro> gasometros { get; set; }
        public DbSet<Medicao> medicoes { get; set; }
        public DbSet<Morador> moradores { get; set; }
        public DbSet<Torre> torres { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new ApartamentoConfiguration());
            builder.ApplyConfiguration(new CondominioConfiguration());
            builder.ApplyConfiguration(new FuncionarioConfiguration());
            builder.ApplyConfiguration(new GasometroConfiguration());
            builder.ApplyConfiguration(new MedicaoConfiguration());
            builder.ApplyConfiguration(new MoradorConfiguration());
            builder.ApplyConfiguration(new TorreConfiguration());
        }
    }
}
