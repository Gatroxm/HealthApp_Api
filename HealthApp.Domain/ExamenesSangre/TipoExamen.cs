namespace HealthApp.Domain.ExamenesSangre;

public class ExamenSangre
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public TipoExamen Tipo { get; private set; }
    public DateTime Fecha { get; private set; }
    public string Resultado { get; private set; }
    public string? Observaciones { get; private set; }

    public ExamenSangre(
        Guid id,
        Guid userId,
        TipoExamen tipo,
        DateTime fecha,
        string resultado,
        string? observaciones = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El Id del examen es inválido");

        if (userId == Guid.Empty)
            throw new ArgumentException("El usuario es obligatorio");

        if (fecha > DateTime.UtcNow)
            throw new ArgumentException("La fecha del examen no puede ser futura");

        if (string.IsNullOrWhiteSpace(resultado))
            throw new ArgumentException("El resultado del examen es obligatorio");

        Id = id;
        UserId = userId;
        Tipo = tipo;
        Fecha = fecha;
        Resultado = resultado;
        Observaciones = observaciones;
    }

    public void ActualizarResultado(string nuevoResultado)
    {
        if (string.IsNullOrWhiteSpace(nuevoResultado))
            throw new ArgumentException("El resultado no puede estar vacío");

        Resultado = nuevoResultado;
    }

    public void ActualizarObservaciones(string? observaciones)
    {
        Observaciones = observaciones;
    }
}
