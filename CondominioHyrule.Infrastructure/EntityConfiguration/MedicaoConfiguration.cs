using CondominioHyrule.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondominioHyrule.Infrastructure.EntityConfiguration
{
    public class MedicaoConfiguration : IEntityTypeConfiguration<Medicao>
    {
        public void Configure(EntityTypeBuilder<Medicao> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.GasometroId).IsRequired();
            builder.Property(x => x.FuncionarioId).IsRequired();
            builder.Property(x => x.DataMedicao).IsRequired();
            builder.Property(x => x.ValorConsumo).HasPrecision(10, 2).IsRequired();

            builder.Property(x => x.Periodicidade)
                .IsRequired()
                .HasConversion<int>();

            builder.HasOne(x => x.Gasometro)
                .WithMany() 
                .HasForeignKey(x => x.GasometroId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Funcionario)
                .WithMany(x => x.Medicoes)
                .HasForeignKey(x => x.FuncionarioId);
        }
    }
}
