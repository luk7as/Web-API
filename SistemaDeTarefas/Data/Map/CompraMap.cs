using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeTarefas.Models;

namespace SistemaDeTarefas.Data.Map
{
    public class CompraMap : IEntityTypeConfiguration<CompraModel>
    {
        public void Configure(EntityTypeBuilder<CompraModel> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Produto)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(x => x.Preco)
                   .IsRequired();

            builder.Property(x => x.Quantidade)
                   .IsRequired();

            builder.HasOne(x => x.Usuario)
                   .WithMany()
                   .HasForeignKey(x => x.UsuarioId);
        }
    }
}

