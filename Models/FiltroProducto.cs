namespace TestMvcApi.Models;

public sealed class FiltroProducto
{
    public string? Opcion { get; set; }
    public int Id { get; set; }
    public bool Guardar { get; set; }
    public bool Confirmar { get; set; }
    public ProductoRequest? Producto { get; set; }
}
