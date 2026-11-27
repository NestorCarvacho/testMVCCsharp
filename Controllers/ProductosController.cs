using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using TestMvcApi.Mid;
using TestMvcApi.Models;

namespace TestMvcApi.Controllers;

public sealed class ProductosController(MidProductos mid) : Controller
{
    public const string Pagina = "/Productos/GestionProductos.cshtml";
    public const string MidRuta = "/Productos/Mid/MidProductos.cs";

    [HttpGet(Pagina)]
    public IActionResult GestionProductos()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Index()
    {
        return Redirect(Pagina);
    }

    [HttpPost(MidRuta)]
    public async Task<IActionResult> Ejecutar([FromBody] FiltroProducto? filtro)
    {
        var opcion = filtro?.Opcion;
        if (string.IsNullOrWhiteSpace(opcion))
        {
            return Json(new
            {
                registros = new
                {
                    resultado = false,
                    mensaje = "El Mid requiere la propiedad opcion."
                }
            });
        }

        if (TestMvcApi.Mid.MidProductos.Opciones.All(item => item.Opcion != opcion))
        {
            return Json(new
            {
                registros = new
                {
                    resultado = false,
                    mensaje = $"La opción '{opcion}' no está en Mid/MidProductos.cs."
                }
            });
        }

        try
        {
            var ejecucion = await mid.EjecutarAsync(filtro!);
            if (ejecucion.Status != StatusCodes.Status200OK)
            {
                return Json(new
                {
                    registros = new
                    {
                        resultado = false,
                        mensaje = ejecucion.Mensaje
                    }
                });
            }

            return Json(new { registros = ejecucion.Registros });
        }
        catch (MySqlException)
        {
            return Json(new
            {
                registros = new
                {
                    resultado = false,
                    mensaje = "No se pudo usar MySQL en localhost:3306. Revisá que el servidor esté en marcha y la cadena de conexión."
                }
            });
        }
        catch (InvalidOperationException exception)
        {
            return Json(new
            {
                registros = new
                {
                    resultado = false,
                    mensaje = exception.Message
                }
            });
        }
    }
}
