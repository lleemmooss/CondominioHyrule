using CondominioHyrule.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondominioHyrule.Infrastructure.EntityConfiguration
{
    public class ApartamentoConfiguration : IEntityTypeConfiguration<Apartamento>
    {
        public void Configure(EntityTypeBuilder<Apartamento> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CondominioId).IsRequired();
            builder.Property(x => x.TorreId).IsRequired();
            builder.Property(x => x.Numero).IsRequired();
            builder.HasMany(x => x.Moradores)
                .WithOne(x => x.Apartamento)
                .HasForeignKey(x => x.ApartamentoId);

            builder.HasOne(x => x.Gasometro)
                   .WithOne(x => x.Apartamento)
                   .HasForeignKey<Gasometro>(x => x.ApartamentoId);

        }
    }
}

