using CondominioHyrule.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CondominioHyrule.Infrastructure.EntityConfiguration
{
    public class CondominioConfiguration : IEntityTypeConfiguration<Condominio>
    {
        public void Configure(EntityTypeBuilder<Condominio> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.Endereco)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.Bairro)
                .HasMaxLength(50)
                .IsRequired();
            builder.Property(x => x.Cep)
                .HasMaxLength(8)
                .IsRequired();
            builder.Property(x => x.Cidade)
                .HasMaxLength(50)
                .IsRequired();
            builder.Property(x => x.Uf)
                .HasMaxLength(2)
                .IsRequired();
            builder.HasMany(x => x.Torres)
                .WithOne(x => x.Condominio)
                .HasForeignKey(x => x.CondominioId);
        }
    }
}
