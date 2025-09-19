using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CondominioHyrule.Domain.Entities;
using CondominioHyrule.Domain.Enums;
using CondominioHyrule.UtilLibrary;

namespace CondominioHyrule.Infrastructure.EntityConfiguration
{
    public class FuncionarioConfiguration : IEntityTypeConfiguration<Funcionario>
    {
        public void Configure(EntityTypeBuilder<Funcionario> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.Username)
                .HasMaxLength(25)
                .IsRequired();
            builder.Property(x => x.Password)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(x => x.UserRole)
                .IsRequired()
                .HasConversion<int>();

            builder.HasData(new Funcionario
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Nome = "Administrador do Sistema",
                Username = "administrador",
                Password = "$2b$10$hP38z30RjHUZGzP6D8/Msu/lPP5Bk6M7WaXpF44RQW72hgMiG6ET2", 
                UserRole = UserRole.Admin
            });
        }
    }
}
