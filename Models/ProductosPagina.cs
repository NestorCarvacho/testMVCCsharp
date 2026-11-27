namespace TestMvcApi.Models;

public sealed record ProductosPagina
{
    public string ListadoOpcion { get; init; } = "listar";
    public string Titulo { get; init; } = "Activos";
    public IReadOnlyList<Producto> Productos { get; init; } = [];
    public IReadOnlyList<AccionApi> Opciones { get; init; } = [];
    public string? Ok { get; init; }
    public string? Error { get; init; }
    public AccionApi? Formulario { get; init; }
    public ProductoRequest Datos { get; init; } = new();
    public int Id { get; init; }
    public bool SoloLectura { get; init; }
    public bool ConfirmarEliminacion { get; init; }
    public string? NombreEliminar { get; init; }
}
