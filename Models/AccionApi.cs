namespace TestMvcApi.Models;

public sealed class AccionApi
{
    public required string Id { get; init; }
    public required string Opcion { get; init; }
    public required string Etiqueta { get; init; }
    public required string Mid { get; init; }
    public required string Procedimiento { get; init; }
    public required string Descripcion { get; init; }
    public bool RequiereId { get; init; }
    public bool AbreFormulario { get; init; }
    public bool SoftDelete { get; init; }
    public IReadOnlyList<CampoAccion> Campos { get; init; } = [];
}

public sealed class CampoAccion
{
    public required string Nombre { get; init; }
    public required string Etiqueta { get; init; }
    public required string Tipo { get; init; }
    public bool Requerido { get; init; }
    public string? Step { get; init; }
    public int? MaxLength { get; init; }
}
