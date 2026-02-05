namespace Consulta_Aplicação.Application.DTOs;

// DTO para Criar: O usuário só envia Nome e CPF
public record PacienteInputDto(string Nome, string Cpf);

// DTO para Listar: Mostramos o Id e o Nome (podemos esconder o CPF por segurança)
public record PacienteOutputDto(int Id, string Nome);