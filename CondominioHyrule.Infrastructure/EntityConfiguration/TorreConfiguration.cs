using CondominioHyrule.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CondominioHyrule.Infrastructure.EntityConfiguration
{
    public class TorreConfiguration : IEntityTypeConfiguration<Torre>
    {
        public void Configure(EntityTypeBuilder<Torre> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Identificacao)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasOne(x => x.Condominio)
                .WithMany(x => x.Torres)
                .HasForeignKey(x => x.CondominioId);
        }
    }
}
