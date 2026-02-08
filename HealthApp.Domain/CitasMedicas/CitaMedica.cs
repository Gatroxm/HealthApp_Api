namespace HealthApp.Domain.CitasMedicas;

public class CitaMedica
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public TipoCita Tipo { get; private set; }
    public DateTime FechaHora { get; private set; }
    public string? Descripcion { get; private set; }
    public EstadoCita Estado { get; private set; }

    public CitaMedica(
        Guid id,
        Guid userId,
        TipoCita tipo,
        DateTime fechaHora,
        string? descripcion = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El Id de la cita es inválido");

        if (userId == Guid.Empty)
            throw new ArgumentException("El usuario es obligatorio");

        if (fechaHora <= DateTime.UtcNow)
            throw new ArgumentException("La cita debe programarse en el futuro");

        Id = id;
        UserId = userId;
        Tipo = tipo;
        FechaHora = fechaHora;
        Descripcion = descripcion;
        Estado = EstadoCita.Pendiente;
    }

    public void Reprogramar(DateTime nuevaFechaHora)
    {
        if (nuevaFechaHora <= DateTime.UtcNow)
            throw new ArgumentException("La nueva fecha debe ser futura");

        FechaHora = nuevaFechaHora;
    }

    public void Cancelar()
    {
        if (Estado == EstadoCita.Cancelada)
            return;

        Estado = EstadoCita.Cancelada;
    }

    public void MarcarComoRealizada()
    {
        if (Estado != EstadoCita.Pendiente)
            throw new InvalidOperationException("Solo se pueden marcar citas pendientes");

        Estado = EstadoCita.Realizada;
    }
}
