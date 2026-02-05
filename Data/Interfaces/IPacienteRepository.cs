namespace Consulta_Aplicação.Data.Interfaces

    using Consulta_Aplicação.Domain.Entities;
using global::Consulta_Aplicação.Domain.Entities;

public interface IPacienteRepository
{
    Task<IEnumerable<Paciente>> ObterTodosAsync();
    Task AdicionarAsync(Paciente paciente);
}
