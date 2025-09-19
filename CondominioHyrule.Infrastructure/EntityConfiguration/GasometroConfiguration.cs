using CondominioHyrule.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondominioHyrule.Infrastructure.EntityConfiguration
{
    public class GasometroConfiguration : IEntityTypeConfiguration<Gasometro>
    {
        public void Configure(EntityTypeBuilder<Gasometro> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Identificador)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasOne(x => x.Apartamento)
                   .WithOne(x => x.Gasometro)
                   .HasForeignKey<Gasometro>(x => x.ApartamentoId);

        }
    }
}

