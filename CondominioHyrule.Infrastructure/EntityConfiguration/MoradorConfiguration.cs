using CondominioHyrule.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondominioHyrule.Infrastructure.EntityConfiguration
{
    public class MoradorConfiguration : IEntityTypeConfiguration<Morador>
    {
        public void Configure(EntityTypeBuilder<Morador> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nome)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.CPF)
                .HasMaxLength(11)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasMaxLength(100);

            builder.Property(x => x.Telefone)
                .HasMaxLength(20);

            builder.Property(x => x.TipoMorador)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.Ativo).IsRequired();
            builder.Property(x => x.DataEntrada).IsRequired();

            builder.Property(x => x.DataSaida);

            builder.HasOne(x => x.Apartamento)
                .WithMany(x => x.Moradores)
                .HasForeignKey(x => x.ApartamentoId);
        }
    }
}

