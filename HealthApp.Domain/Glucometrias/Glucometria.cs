namespace HealthApp.Domain.Glucometrias;

public class Glucometria
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public int Valor { get; private set; }
    public DateTime FechaHora { get; private set; }
    public string? Nota { get; private set; }

    public Glucometria(Guid id, Guid userId, int valor, DateTime fechaHora, string? nota = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El Id de la glucometría es inválido");

        if (userId == Guid.Empty)
            throw new ArgumentException("El usuario es obligatorio");

        if (valor <= 0)
            throw new ArgumentException("El valor de la glucometría debe ser mayor a cero");

        if (fechaHora > DateTime.UtcNow)
            throw new ArgumentException("La fecha de la glucometría no puede ser futura");

        Id = id;
        UserId = userId;
        Valor = valor;
        FechaHora = fechaHora;
        Nota = nota;
    }

    public void UpdateValor(int nuevoValor)
    {
        if (nuevoValor <= 0)
            throw new ArgumentException("El valor de la glucometría debe ser mayor a cero");

        Valor = nuevoValor;
    }

    public void UpdateNota(string? nota)
    {
        Nota = nota;
    }
}
