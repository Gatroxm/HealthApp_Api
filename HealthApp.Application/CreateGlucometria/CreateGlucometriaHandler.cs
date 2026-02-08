namespace HealthApp.Application.Glucometrias.CreateGlucometria;

public class CreateGlucometriaHandler
{
    private readonly IGlucometriaRepository _glucometriaRepository;

    public CreateGlucometriaHandler(IGlucometriaRepository glucometriaRepository)
    {
        _glucometriaRepository = glucometriaRepository;
    }

    public async Task<CreateGlucometriaResult> HandleAsync(CreateGlucometriaCommand command)
    {
        var glucometria = new Glucometria(
            Guid.NewGuid(),
            command.UserId,
            command.Valor,
            command.FechaHora,
            command.Nota
        );

        await _glucometriaRepository.AddAsync(glucometria);

        return new CreateGlucometriaResult
        {
            Id = glucometria.Id,
            Valor = glucometria.Valor,
            FechaHora = glucometria.FechaHora
        };
    }
}
