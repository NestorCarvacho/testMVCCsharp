using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace TestMvcApi.Data;

public sealed class AD_Global
{
    private string? _connectionString;
    private MySqlConnection? _connection;
    private MySqlCommand? _command;

    public AD_Global()
    {
    }

    public LIB_ControlResultado DBOpen(int timeOut = -1)
    {
        var oCRB = EstadoConexion();
        var hayQueAbrir = !oCRB.Resultado;
        if (!hayQueAbrir)
        {
            return new LIB_ControlResultado();
        }

        try
        {
            if (string.IsNullOrEmpty(_connectionString))
            {
                _connectionString = CadenaConexion();
            }

            _connection = new MySqlConnection(_connectionString);
            _command = _connection.CreateCommand();
            if (timeOut >= 0)
            {
                _command.CommandTimeout = timeOut;
            }

            _connection.Open();
            return new LIB_ControlResultado();
        }
        catch (MySqlException ex)
        {
            var fallo = new LIB_ControlResultado();
            fallo.SetBadResult("Conexión no establecida con el origen de datos", $"({ex.Number}){ex.Message}");
            fallo.Codigo = ex.Number.ToString();
            return fallo;
        }
        catch (Exception ex)
        {
            var fallo = new LIB_ControlResultado();
            fallo.SetBadResult("Conexión no establecida con el origen de datos", ex.Message);
            return fallo;
        }
    }

    public string NameProcedure
    {
        set
        {
            if (_command is null || _connection is null)
            {
                throw new InvalidOperationException("DBOpen no dejó una conexión abierta.");
            }

            _command.Connection = _connection;
            _command.CommandType = CommandType.StoredProcedure;
            _command.CommandText = value;
            _command.Parameters.Clear();
        }
    }

    public LIB_ControlResultado AddParameter(string sName, object? oValue)
    {
        var tipo = oValue switch
        {
            int => MySqlDbType.Int32,
            long => MySqlDbType.Int64,
            decimal => MySqlDbType.Decimal,
            bool => MySqlDbType.Byte,
            DateTime => MySqlDbType.DateTime,
            _ => MySqlDbType.VarChar
        };
        var largo = oValue is string texto ? texto.Length : -1;
        return AddParameter(sName, oValue, ParameterDirection.Input, tipo, largo);
    }

    public LIB_ControlResultado AddParameter(
        string sName,
        object? oValue,
        ParameterDirection direction,
        MySqlDbType typeData,
        int iLargo = -1)
    {
        var oCRB = EstadoConexion();
        if (!oCRB.Resultado || _command is null)
        {
            return oCRB;
        }

        try
        {
            var parametro = new MySqlParameter(sName, typeData)
            {
                Direction = direction,
                Value = oValue ?? DBNull.Value
            };
            if (iLargo >= 0)
            {
                parametro.Size = iLargo;
            }

            _command.Parameters.Add(parametro);
            return new LIB_ControlResultado();
        }
        catch (Exception ex)
        {
            var fallo = new LIB_ControlResultado();
            fallo.SetBadResult("Excepción ocurrida al agregar un parámetro", ex.Message);
            return fallo;
        }
    }

    public LIB_ControlResultado ExecuteDataReader(ref MySqlDataReader? oReader)
    {
        var oCRB = EstadoConexion();
        if (!oCRB.Resultado || _command is null)
        {
            return oCRB;
        }

        try
        {
            oReader = _command.ExecuteReader();
            return new LIB_ControlResultado();
        }
        catch (MySqlException ex)
        {
            oReader = null;
            var fallo = new LIB_ControlResultado();
            fallo.SetBadResult(
                "No se pudo ejecutar el procedimiento almacenado de retorno de información llamado " + _command.CommandText,
                $"({ex.Number}) {ex.Message}");
            fallo.Codigo = ex.Number.ToString();
            return fallo;
        }
    }

    public string? getParameterString(string sName)
    {
        var parametro = _command?.Parameters
            .Cast<MySqlParameter>()
            .FirstOrDefault(item => item.ParameterName == sName);
        return parametro?.Value as string;
    }

    public LIB_ControlResultado DBClose(ref MySqlDataReader? oReader)
    {
        var oCRB = new LIB_ControlResultado();
        try
        {
            if (oReader is { IsClosed: false })
            {
                oReader.Close();
                oReader.Dispose();
                oReader = null;
            }
        }
        catch (Exception ex)
        {
            oCRB.SetBadResult("No se logró cerrar el contenedor de información (MySqlDataReader)", ex.Message);
        }

        var cierre = DBClose();
        return oCRB.Resultado ? cierre : oCRB;
    }

    public LIB_ControlResultado DBClose()
    {
        var oCRB = EstadoConexion();
        if (!oCRB.Resultado)
        {
            _command?.Dispose();
            _command = null;
            return new LIB_ControlResultado();
        }

        try
        {
            _connection?.Close();
            _connection?.Dispose();
            _connection = null;
            _command?.Dispose();
            _command = null;
            return new LIB_ControlResultado();
        }
        catch (Exception ex)
        {
            var fallo = new LIB_ControlResultado();
            fallo.SetBadResult("Conexión establecida con el origen de datos no terminada correctamente", ex.Message);
            return fallo;
        }
    }

    private static string CadenaConexion()
    {
        var entorno = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{entorno}.json", optional: true)
            .Build();

        return config.GetConnectionString("MySql")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:MySql en appsettings.json.");
    }

    private LIB_ControlResultado EstadoConexion()
    {
        var oCRB = new LIB_ControlResultado();
        if (_connection is null)
        {
            oCRB.SetBadResult("La conexión con el origen de datos no ha sido inicializada", "objConn.State es null");
        }
        else if (_connection.State == ConnectionState.Open)
        {
            oCRB.Resultado = true;
        }
        else
        {
            oCRB.SetBadResult("La conexión con el origen de datos no ha sido establecida", "objConn.State no es Open");
        }

        return oCRB;
    }

    public static int? getDBValueInt(MySqlDataReader oItem, string sField)
    {
        int? oValor = null;
        int iPos = PosicionColumna(oItem, sField);

        if (iPos > -1)
            oValor = oItem.GetInt32(iPos);

        return oValor;
    }

    public static long? getDBValueLng(MySqlDataReader oItem, string sField)
    {
        long? oValor = null;
        int iPos = PosicionColumna(oItem, sField);

        if (iPos > -1)
            oValor = oItem.GetInt64(iPos);

        return oValor;
    }

    public static string? getDBValueStr(MySqlDataReader oItem, string sField)
    {
        string? oValor = null;
        int iPos = PosicionColumna(oItem, sField);

        if (iPos > -1)
            oValor = oItem.GetString(iPos);

        return oValor;
    }

    public static decimal? getDBValueDec(MySqlDataReader oItem, string sField)
    {
        decimal? oValor = null;
        int iPos = PosicionColumna(oItem, sField);

        if (iPos > -1)
            oValor = oItem.GetDecimal(iPos);

        return oValor;
    }

    public static DateTime? getDBValueDT(MySqlDataReader oItem, string sField)
    {
        DateTime? oValor = null;
        int iPos = PosicionColumna(oItem, sField);

        if (iPos > -1)
            oValor = oItem.GetDateTime(iPos);

        return oValor;
    }

    public static bool? getDBValueBol(MySqlDataReader oItem, string sField)
    {
        bool? oValor = null;
        int iPos = PosicionColumna(oItem, sField);

        if (iPos > -1)
            oValor = oItem.GetBoolean(iPos);

        return oValor;
    }

    public static int PosicionColumna(MySqlDataReader oItem, string sField)
    {
        int iPosicion = -1;

        for (int i = 0; i < oItem.FieldCount; i++)
        {
            if (oItem.GetName(i) == sField)
            {
                if (oItem.IsDBNull(i) == false)
                    iPosicion = i;

                break;
            }
        }

        return iPosicion;
    }
}
