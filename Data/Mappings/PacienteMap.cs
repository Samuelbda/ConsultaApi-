using Consulta_Aplicação.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Consulta_Aplicação.Data.Mappings;

public class PacienteMap : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.ToTable("Pacientes"); // Nome da tabela no SQL
        builder.HasKey(x => x.Id);    // Chave primária

        builder.Property(x => x.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Cpf)
            .IsRequired()
            .HasMaxLength(11);
        //criando manualmente o mapeamento o banco com seus campos e regras
        //persistence do video = mappings daqui
    }
}