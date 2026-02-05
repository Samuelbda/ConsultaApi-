using Consulta_Aplicação.Data.Context;
using Consulta_Aplicação.Domain.Entities;
using Consulta_Aplicação.Data.Context;
using Consulta_Aplicação.Domain.Entities;
using Consulta_Aplicação.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Consulta_Aplicação.Data.Repositories
{
    public class PacienteRepository(AppDbContext context) : IPacienteRepository
    {
        public async Task<IEnumerable<Paciente>> ObterTodosAsync()
        {
            return await context.Pacientes.ToListAsync();
        }

        public async Task AdicionarAsync(Paciente paciente)
        {
            context.Pacientes.Add(paciente);
            await context.SaveChangesAsync();
        }