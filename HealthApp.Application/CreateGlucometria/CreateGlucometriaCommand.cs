namespace HealthApp.Application.Glucometrias.CreateGlucometria;

public class CreateGlucometriaCommand
{
    public Guid UserId { get; init; }
    public int Valor { get; init; }
    public DateTime FechaHora { get; init; }
    public string? Nota { get; init; }
}
