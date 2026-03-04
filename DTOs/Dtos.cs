namespace ApiClinica.DTOs;

// ---- Auth DTOs ----
public record LoginDto(string Nickname, string Password);

public record RegisterDto(
    string Nickname,
    string Password,
    string Firstname,
    string Lastname,
    int Role
);

public record AuthResponseDto(string Token, string Nickname, string Firstname, string Lastname, string Role);

// ---- Paciente DTOs ----
public record PacienteCreateDto(
    string NombreCompleto,
    DateOnly FechaNacimiento,
    string? Sexo,
    string? Direccion,
    string? Telefono,
    string? ContactoEmergenciaNombre,
    string? ContactoEmergenciaTelefono
);

public record PacienteUpdateDto(
    string? NombreCompleto,
    DateOnly? FechaNacimiento,
    string? Sexo,
    string? Direccion,
    string? Telefono,
    string? ContactoEmergenciaNombre,
    string? ContactoEmergenciaTelefono
);

// ---- Antecedente Médico DTOs ----
public record AntecedenteCreateDto(
    int IdPaciente,
    string? Alergias,
    string? CirugiasPrevias,
    string? EnfermedadesCronicas,
    string? AntecedentesFamiliares
);

public record AntecedenteUpdateDto(
    string? Alergias,
    string? CirugiasPrevias,
    string? EnfermedadesCronicas,
    string? AntecedentesFamiliares
);

// ---- Cita DTOs ----
public record CitaCreateDto(
    int IdPaciente,
    DateTime FechaHoraCita,
    int DuracionMinutos,
    string? MotivoBreve
);

public record CitaUpdateDto(
    DateTime? FechaHoraCita,
    int? DuracionMinutos,
    string? Estatus,
    string? MotivoBreve
);

// ---- Consulta DTOs ----
public record ConsultaCreateDto(
    int IdCita,
    int IdPaciente,
    string? MotivoConsulta,
    decimal? PesoKg,
    string? PresionArterial,
    decimal? TemperaturaC,
    string? Sintomas,
    string? Diagnostico,
    // Datos para receta (se envían al microservicio de pagos)
    string? Prescripcion,
    string? IndicacionesExtra,
    // Monto de la consulta
    decimal? MontoPago,
    string? MetodoPago
);

public record ConsultaUpdateDto(
    string? MotivoConsulta,
    decimal? PesoKg,
    string? PresionArterial,
    decimal? TemperaturaC,
    string? Sintomas,
    string? Diagnostico
);
