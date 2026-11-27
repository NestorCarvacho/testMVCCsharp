using TestMvcApi.Data;
using TestMvcApi.Models;

namespace TestMvcApi.Mid;

public sealed class MidProductos(ProductoRepository productos)
{
    public const string Ruta = "Mid/MidProductos.cs";

    private static readonly IReadOnlyList<CampoAccion> CamposProducto =
    [
        new()
        {
            Nombre = "nombre",
            Etiqueta = "Nombre",
            Tipo = "text",
            Requerido = true,
            MaxLength = 120
        },
        new()
        {
            Nombre = "descripcion",
            Etiqueta = "Descripción",
            Tipo = "textarea",
            MaxLength = 500
        },
        new()
        {
            Nombre = "precio",
            Etiqueta = "Precio",
            Tipo = "number",
            Requerido = true,
            Step = "0.01"
        },
        new()
        {
            Nombre = "stock",
            Etiqueta = "Stock",
            Tipo = "number",
            Requerido = true,
            Step = "1"
        }
    ];

    public static readonly IReadOnlyList<AccionApi> Opciones =
    [
        new()
        {
            Id = "listar",
            Opcion = "listar",
            Etiqueta = "Listar",
            Mid = Ruta,
            Procedimiento = "sp_producto_listar",
            Descripcion = "Devuelve los productos con activo = 1."
        },
        new()
        {
            Id = "listarEliminados",
            Opcion = "listareliminados",
            Etiqueta = "Ver eliminados",
            Mid = Ruta,
            Procedimiento = "sp_producto_listar_eliminados",
            Descripcion = "Devuelve las filas que el soft delete dejó con activo = 0."
        },
        new()
        {
            Id = "crear",
            Opcion = "crear",
            Etiqueta = "Crear",
            Mid = Ruta,
            Procedimiento = "sp_producto_crear",
            Descripcion = "Inserta un producto activo.",
            AbreFormulario = true,
            Campos = CamposProducto
        },
        new()
        {
            Id = "obtener",
            Opcion = "obtener",
            Etiqueta = "Ver",
            Mid = Ruta,
            Procedimiento = "sp_producto_obtener",
            Descripcion = "Trae un producto por id, esté activo o eliminado.",
            RequiereId = true
        },
        new()
        {
            Id = "editar",
            Opcion = "editar",
            Etiqueta = "Editar",
            Mid = Ruta,
            Procedimiento = "sp_producto_editar",
            Descripcion = "Actualiza un producto que sigue activo.",
            RequiereId = true,
            AbreFormulario = true,
            Campos = CamposProducto
        },
        new()
        {
            Id = "eliminar",
            Opcion = "eliminar",
            Etiqueta = "Eliminar",
            Mid = Ruta,
            Procedimiento = "sp_producto_eliminar",
            Descripcion = "Soft delete: no borra la fila. Pone activo = 0 y fecha_eliminacion.",
            RequiereId = true,
            SoftDelete = true
        }
    ];

    public async Task<EjecucionMid> EjecutarAsync(FiltroProducto filtro)
    {
        switch (filtro.Opcion)
        {
            case "listar":
            {
                List<Producto>? lista = null;
                var oCRB = productos.Listar(ref lista);
                return Resultado(oCRB, lista ?? []);
            }
            case "listareliminados":
            {
                List<Producto>? lista = null;
                var oCRB = productos.ListarEliminados(ref lista);
                return Resultado(oCRB, lista ?? []);
            }
            case "obtener":
                return await ObtenerAsync(filtro.Id);
            case "crear":
                return await CrearAsync(filtro.Producto);
            case "editar":
                return await EditarAsync(filtro.Id, filtro.Producto);
            case "eliminar":
                return await EliminarAsync(filtro.Id);
            default:
                return EjecucionMid.Fallo(
                    StatusCodes.Status400BadRequest,
                    $"La opción '{filtro.Opcion}' no está implementada en el Mid.");
        }
    }

    private async Task<EjecucionMid> ObtenerAsync(int id)
    {
        if (id <= 0)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, "La opción obtener requiere id.");
        }

        Producto? producto = null;
        var oCRB = productos.Obtener(id, ref producto);
        if (!oCRB.Resultado)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, oCRB.Mensaje);
        }

        return producto is null
            ? EjecucionMid.Fallo(StatusCodes.Status404NotFound, "No hay un producto con ese id.")
            : EjecucionMid.Ok(producto);
    }

    private async Task<EjecucionMid> CrearAsync(ProductoRequest? request)
    {
        var error = Validar(request);
        if (error is not null)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, error);
        }

        Producto? producto = null;
        var oCRB = productos.Crear(request!, ref producto);
        if (!oCRB.Resultado)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, oCRB.Mensaje);
        }

        return producto is null
            ? EjecucionMid.Fallo(StatusCodes.Status400BadRequest, "sp_producto_crear no devolvió la fila.")
            : EjecucionMid.Ok(producto);
    }

    private async Task<EjecucionMid> EditarAsync(int id, ProductoRequest? request)
    {
        if (id <= 0)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, "La opción editar requiere id.");
        }

        var error = Validar(request);
        if (error is not null)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, error);
        }

        Producto? editado = null;
        var oCRB = productos.Editar(id, request!, ref editado);
        if (!oCRB.Resultado)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, oCRB.Mensaje);
        }

        return editado is null
            ? EjecucionMid.Fallo(StatusCodes.Status404NotFound, "El producto no existe o ya fue eliminado.")
            : EjecucionMid.Ok(editado);
    }

    private async Task<EjecucionMid> EliminarAsync(int id)
    {
        if (id <= 0)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, "La opción eliminar requiere id.");
        }

        var filas = 0;
        var oCRB = productos.Eliminar(id, ref filas);
        if (!oCRB.Resultado)
        {
            return EjecucionMid.Fallo(StatusCodes.Status400BadRequest, oCRB.Mensaje);
        }

        return filas > 0
            ? EjecucionMid.Ok(new
            {
                resultado = true,
                mensaje = "Producto marcado como eliminado. La fila sigue en MySQL.",
                id
            })
            : EjecucionMid.Fallo(StatusCodes.Status404NotFound, "El producto no existe o ya fue eliminado.");
    }

    private static EjecucionMid Resultado(LIB_ControlResultado oCRB, object? registros)
    {
        return oCRB.Resultado
            ? EjecucionMid.Ok(registros)
            : EjecucionMid.Fallo(StatusCodes.Status400BadRequest, oCRB.Mensaje);
    }

    private static string? Validar(ProductoRequest? request)
    {
        if (request is null)
        {
            return "El Mid requiere el objeto producto.";
        }

        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return "El nombre es obligatorio.";
        }

        if (request.Nombre.Trim().Length > 120)
        {
            return "El nombre admite hasta 120 caracteres.";
        }

        if (request.Descripcion is { Length: > 500 })
        {
            return "La descripción admite hasta 500 caracteres.";
        }

        if (request.Precio < 0)
        {
            return "El precio no puede ser negativo.";
        }

        if (request.Stock < 0)
        {
            return "El stock no puede ser negativo.";
        }

        return null;
    }
}

public sealed class EjecucionMid
{
    public int Status { get; init; }
    public string? Mensaje { get; init; }
    public object? Registros { get; init; }

    public static EjecucionMid Ok(object? registros) => new()
    {
        Status = StatusCodes.Status200OK,
        Registros = registros
    };

    public static EjecucionMid Fallo(int status, string mensaje) => new()
    {
        Status = status,
        Mensaje = mensaje
    };
}
