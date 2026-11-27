using MySqlConnector;
using TestMvcApi.Models;

namespace TestMvcApi.Data;

public sealed class ProductoRepository
{
    public LIB_ControlResultado Listar(ref List<Producto>? productos)
    {
        LIB_ControlResultado oCRB = new LIB_ControlResultado();
        AD_Global oDB = new AD_Global();
        MySqlDataReader? oFuente = null;
        Producto oItemInfo;

        oCRB = oDB.DBOpen(300);

        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "sp_producto_listar";
        }

        if (oCRB.Resultado)
            oCRB = oDB.ExecuteDataReader(ref oFuente);

        if (oCRB.Resultado && oFuente != null)
        {
            while (oFuente.Read())
            {
                oItemInfo = new Producto();
                oItemInfo.Id = AD_Global.getDBValueInt(oFuente, "Id") ?? 0;
                oItemInfo.Nombre = AD_Global.getDBValueStr(oFuente, "Nombre") ?? "";
                oItemInfo.Descripcion = AD_Global.getDBValueStr(oFuente, "Descripcion");
                oItemInfo.Precio = AD_Global.getDBValueDec(oFuente, "Precio") ?? 0;
                oItemInfo.Stock = AD_Global.getDBValueInt(oFuente, "Stock") ?? 0;
                oItemInfo.Activo = AD_Global.getDBValueBol(oFuente, "Activo") ?? false;
                oItemInfo.FechaCreacion = AD_Global.getDBValueDT(oFuente, "FechaCreacion") ?? default;
                oItemInfo.FechaModificacion = AD_Global.getDBValueDT(oFuente, "FechaModificacion");
                oItemInfo.FechaEliminacion = AD_Global.getDBValueDT(oFuente, "FechaEliminacion");

                if (productos == null) productos = new List<Producto>();
                productos.Add(oItemInfo);
            }
        }

        oDB.DBClose();

        return oCRB;
    }

    public LIB_ControlResultado ListarEliminados(ref List<Producto>? productos)
    {
        LIB_ControlResultado oCRB = new LIB_ControlResultado();
        AD_Global oDB = new AD_Global();
        MySqlDataReader? oFuente = null;
        Producto oItemInfo;

        oCRB = oDB.DBOpen(300);

        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "sp_producto_listar_eliminados";
        }

        if (oCRB.Resultado)
            oCRB = oDB.ExecuteDataReader(ref oFuente);

        if (oCRB.Resultado && oFuente != null)
        {
            while (oFuente.Read())
            {
                oItemInfo = new Producto();
                oItemInfo.Id = AD_Global.getDBValueInt(oFuente, "Id") ?? 0;
                oItemInfo.Nombre = AD_Global.getDBValueStr(oFuente, "Nombre") ?? "";
                oItemInfo.Descripcion = AD_Global.getDBValueStr(oFuente, "Descripcion");
                oItemInfo.Precio = AD_Global.getDBValueDec(oFuente, "Precio") ?? 0;
                oItemInfo.Stock = AD_Global.getDBValueInt(oFuente, "Stock") ?? 0;
                oItemInfo.Activo = AD_Global.getDBValueBol(oFuente, "Activo") ?? false;
                oItemInfo.FechaCreacion = AD_Global.getDBValueDT(oFuente, "FechaCreacion") ?? default;
                oItemInfo.FechaModificacion = AD_Global.getDBValueDT(oFuente, "FechaModificacion");
                oItemInfo.FechaEliminacion = AD_Global.getDBValueDT(oFuente, "FechaEliminacion");

                if (productos == null) productos = new List<Producto>();
                productos.Add(oItemInfo);
            }
        }

        oDB.DBClose();

        return oCRB;
    }

    public LIB_ControlResultado Obtener(int id, ref Producto? producto)
    {
        LIB_ControlResultado oCRB = new LIB_ControlResultado();
        AD_Global oDB = new AD_Global();
        MySqlDataReader? oFuente = null;

        oCRB = oDB.DBOpen(300);

        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "sp_producto_obtener";
            oCRB = oDB.AddParameter("p_id", id);
        }

        if (oCRB.Resultado)
            oCRB = oDB.ExecuteDataReader(ref oFuente);

        if (oCRB.Resultado && oFuente != null && oFuente.Read())
        {
            producto = new Producto();
            producto.Id = AD_Global.getDBValueInt(oFuente, "Id") ?? 0;
            producto.Nombre = AD_Global.getDBValueStr(oFuente, "Nombre") ?? "";
            producto.Descripcion = AD_Global.getDBValueStr(oFuente, "Descripcion");
            producto.Precio = AD_Global.getDBValueDec(oFuente, "Precio") ?? 0;
            producto.Stock = AD_Global.getDBValueInt(oFuente, "Stock") ?? 0;
            producto.Activo = AD_Global.getDBValueBol(oFuente, "Activo") ?? false;
            producto.FechaCreacion = AD_Global.getDBValueDT(oFuente, "FechaCreacion") ?? default;
            producto.FechaModificacion = AD_Global.getDBValueDT(oFuente, "FechaModificacion");
            producto.FechaEliminacion = AD_Global.getDBValueDT(oFuente, "FechaEliminacion");
        }

        oDB.DBClose();

        return oCRB;
    }

    public LIB_ControlResultado Crear(ProductoRequest request, ref Producto? producto)
    {
        LIB_ControlResultado oCRB = new LIB_ControlResultado();
        AD_Global oDB = new AD_Global();
        MySqlDataReader? oFuente = null;

        oCRB = oDB.DBOpen(300);

        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "sp_producto_crear";
            oCRB = oDB.AddParameter("p_nombre", request.Nombre!.Trim());
            oCRB = oDB.AddParameter("p_descripcion", string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim());
            oCRB = oDB.AddParameter("p_precio", request.Precio);
            oCRB = oDB.AddParameter("p_stock", request.Stock);
        }

        if (oCRB.Resultado)
            oCRB = oDB.ExecuteDataReader(ref oFuente);

        if (oCRB.Resultado && oFuente != null && oFuente.Read())
        {
            producto = new Producto();
            producto.Id = AD_Global.getDBValueInt(oFuente, "Id") ?? 0;
            producto.Nombre = AD_Global.getDBValueStr(oFuente, "Nombre") ?? "";
            producto.Descripcion = AD_Global.getDBValueStr(oFuente, "Descripcion");
            producto.Precio = AD_Global.getDBValueDec(oFuente, "Precio") ?? 0;
            producto.Stock = AD_Global.getDBValueInt(oFuente, "Stock") ?? 0;
            producto.Activo = AD_Global.getDBValueBol(oFuente, "Activo") ?? false;
            producto.FechaCreacion = AD_Global.getDBValueDT(oFuente, "FechaCreacion") ?? default;
            producto.FechaModificacion = AD_Global.getDBValueDT(oFuente, "FechaModificacion");
            producto.FechaEliminacion = AD_Global.getDBValueDT(oFuente, "FechaEliminacion");
        }

        oDB.DBClose();

        return oCRB;
    }

    public LIB_ControlResultado Editar(int id, ProductoRequest request, ref Producto? producto)
    {
        LIB_ControlResultado oCRB = new LIB_ControlResultado();
        AD_Global oDB = new AD_Global();
        MySqlDataReader? oFuente = null;

        oCRB = oDB.DBOpen(300);

        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "sp_producto_editar";
            oCRB = oDB.AddParameter("p_id", id);
            oCRB = oDB.AddParameter("p_nombre", request.Nombre!.Trim());
            oCRB = oDB.AddParameter("p_descripcion", string.IsNullOrWhiteSpace(request.Descripcion) ? null : request.Descripcion.Trim());
            oCRB = oDB.AddParameter("p_precio", request.Precio);
            oCRB = oDB.AddParameter("p_stock", request.Stock);
        }

        if (oCRB.Resultado)
            oCRB = oDB.ExecuteDataReader(ref oFuente);

        if (oCRB.Resultado && oFuente != null && oFuente.Read())
        {
            producto = new Producto();
            producto.Id = AD_Global.getDBValueInt(oFuente, "Id") ?? 0;
            producto.Nombre = AD_Global.getDBValueStr(oFuente, "Nombre") ?? "";
            producto.Descripcion = AD_Global.getDBValueStr(oFuente, "Descripcion");
            producto.Precio = AD_Global.getDBValueDec(oFuente, "Precio") ?? 0;
            producto.Stock = AD_Global.getDBValueInt(oFuente, "Stock") ?? 0;
            producto.Activo = AD_Global.getDBValueBol(oFuente, "Activo") ?? false;
            producto.FechaCreacion = AD_Global.getDBValueDT(oFuente, "FechaCreacion") ?? default;
            producto.FechaModificacion = AD_Global.getDBValueDT(oFuente, "FechaModificacion");
            producto.FechaEliminacion = AD_Global.getDBValueDT(oFuente, "FechaEliminacion");
        }

        oDB.DBClose();

        return oCRB;
    }

    public LIB_ControlResultado Eliminar(int id, ref int filas)
    {
        LIB_ControlResultado oCRB = new LIB_ControlResultado();
        AD_Global oDB = new AD_Global();
        MySqlDataReader? oFuente = null;

        oCRB = oDB.DBOpen(300);

        if (oCRB.Resultado)
        {
            oDB.NameProcedure = "sp_producto_eliminar";
            oCRB = oDB.AddParameter("p_id", id);
        }

        if (oCRB.Resultado)
            oCRB = oDB.ExecuteDataReader(ref oFuente);

        if (oCRB.Resultado && oFuente != null && oFuente.Read())
            filas = AD_Global.getDBValueInt(oFuente, "Filas") ?? 0;

        oDB.DBClose();

        return oCRB;
    }
}
