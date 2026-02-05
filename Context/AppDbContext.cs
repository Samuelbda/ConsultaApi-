using Consulta_Aplicação.Data.Mappings;
using Consulta_Aplicação.Domain.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Consulta_Aplicação.Data.Context
{
    public class AppDbContext(AppDbContext<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Paciente> Pacientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Isso diz ao banco para seguir as regras que definimos no PacienteMap
            modelBuilder.ApplyConfiguration(new PacienteMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}
