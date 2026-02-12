using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


#region csCaptura
/// <summary>
/// Descripción breve de csCaptura
/// </summary>
public class csCaptura
{
    private dalGeneral.Dal cDatos = new dalGeneral.Dal("CnBD");
    private string _sParametros = string.Empty;
    private csValidation cValida = new csValidation();

    private DataTable _dtcaptura = new DataTable();
    public DataTable DtCaptura
    {
        set { _dtcaptura = value; }
        get { return _dtcaptura; }
    }

    private DataSet _dscaptura = new DataSet();
    public DataSet DsCaptura
    {
        set { _dscaptura = value; }
        get { return _dscaptura; }
    }

    public csCaptura()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    private string _Mensaje = string.Empty;
    public string Mensaje
    {
        get { return _Mensaje; }
    }

    private DataTable _dtDatos;
    public DataTable DtDatos
    {
        get
        {
            return _dtDatos;
        }
    }

    //CONSULTAR TIPO COTIZANTES
    /// <summary>
    /// Consulta tipo cotizante.
    /// </summary>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaTipoCotizante(string IdRegimen)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdRegimen,"dbo.paConsultaTipoCotizante"))
            {
                _dtDatos = cDatos.SetRespuesta.Tables[0];
                return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    /// <summary>

    /// Datos captura.

    /// </summary>

    /// <returns>Resultado de la operación.</returns>

    public DataTable DatosCaptura()
    {
        _dtcaptura.Columns.Add("IdProduccion", typeof(string));
        _dtcaptura.Columns.Add("IdAsignacion", typeof(string));
        _dtcaptura.Columns.Add("IdCaptura", typeof(string));

        _dtcaptura.Columns.Add("FechaSolicitud", typeof(string));
        _dtcaptura.Columns.Add("TipoRegimen", typeof(string));
        _dtcaptura.Columns.Add("TipoCotizante", typeof(string));
        _dtcaptura.Columns.Add("TipoBeneficiario", typeof(string));
        _dtcaptura.Columns.Add("TrabajadorId", typeof(string));
        _dtcaptura.Columns.Add("TrabajadorTipoId", typeof(string));
        _dtcaptura.Columns.Add("BeneficiarioId", typeof(string));
        _dtcaptura.Columns.Add("BeneficiarioTipoId", typeof(string));
        _dtcaptura.Columns.Add("Nombre1", typeof(string));
        _dtcaptura.Columns.Add("Nombre2", typeof(string));
        _dtcaptura.Columns.Add("Apellido1", typeof(string));
        _dtcaptura.Columns.Add("Apellido2", typeof(string));
        _dtcaptura.Columns.Add("FechaNacimiento", typeof(string));
        _dtcaptura.Columns.Add("IdGenero", typeof(string));
        _dtcaptura.Columns.Add("IdSisben", typeof(string));
        _dtcaptura.Columns.Add("IdPoblacionE", typeof(string));
        _dtcaptura.Columns.Add("Direccion", typeof(string));
        _dtcaptura.Columns.Add("Dpto", typeof(string));
        _dtcaptura.Columns.Add("Ciudad", typeof(string));
        _dtcaptura.Columns.Add("IdZona", typeof(string));
        _dtcaptura.Columns.Add("Telefono", typeof(string));
        _dtcaptura.Columns.Add("Celular", typeof(string));
        _dtcaptura.Columns.Add("Correo", typeof(string));
        _dtcaptura.Columns.Add("IdIps", typeof(string));
        _dtcaptura.Columns.Add("IdParentesco", typeof(string));
        //_dtcaptura.Columns.Add("DptoB", typeof(string));
        //_dtcaptura.Columns.Add("CiudadB", typeof(string));
        //_dtcaptura.Columns.Add("IdIpsBen", typeof(string));
        _dtcaptura.Columns.Add("RazonSocial", typeof(string));
        _dtcaptura.Columns.Add("EmpleadorId", typeof(string));
        _dtcaptura.Columns.Add("EmpleadorTipoId", typeof(string));
        _dtcaptura.Columns.Add("DireccionEmpresa", typeof(string));
        _dtcaptura.Columns.Add("DptoEmpresa", typeof(string));
        _dtcaptura.Columns.Add("CiudadEmpresa", typeof(string));
        _dtcaptura.Columns.Add("TelefonoEmpresa", typeof(string));
        _dtcaptura.Columns.Add("CelularEmpresa", typeof(string));
        _dtcaptura.Columns.Add("CorreoEmpresa", typeof(string));
        _dtcaptura.Columns.Add("FechaIngreso", typeof(string));
        _dtcaptura.Columns.Add("IdOcupacion", typeof(string));
        _dtcaptura.Columns.Add("Salario", typeof(string));

        //_dtcaptura.Columns.Add("TipoAfiliado", typeof(string));
        _dtcaptura.Columns.Add("IdGeneroIdent", typeof(string));
        _dtcaptura.Columns.Add("SexoOtro", typeof(string));
        _dtcaptura.Columns.Add("IdNacionalidad", typeof(string));
        _dtcaptura.Columns.Add("DptoLugar", typeof(string));
        _dtcaptura.Columns.Add("CiudadLugar", typeof(string));
        _dtcaptura.Columns.Add("IdEtnia", typeof(string));
        _dtcaptura.Columns.Add("ComunidadIndigena", typeof(string));
        _dtcaptura.Columns.Add("Discapacidad", typeof(string));
        _dtcaptura.Columns.Add("Categoria", typeof(string));
        return _dtcaptura;
    }

    /// <summary>

    /// Insertar captura grupo familiar.

    /// </summary>

    /// <param name="dtGF">Parámetro dtGF.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool InsertarCapturaGrupoFamiliar(DataTable dtGF)
    {
        string sSql = string.Empty;

        try
        {
            sSql = "dbo.paInsertarGrupoFamiliar";
            

            if (dtGF.Rows.Count > 0)
            {
                for (int I = 0; I <= Convert.ToInt32(dtGF.Rows.Count) - 1; I++)
                {
                    _sParametros = dtGF.Rows[I]["IdProduccion"].ToString() + "," + dtGF.Rows[I]["IdAsignacion"].ToString() + "," + dtGF.Rows[I]["IdCaptura"].ToString() + "," +
                        dtGF.Rows[I]["FechaSolicitud"].ToString() + "," + dtGF.Rows[I]["TipoRegimen"].ToString() + "," + dtGF.Rows[I]["TipoCotizante"].ToString() + "," +

                        dtGF.Rows[I]["TipoBeneficiario"].ToString() + "," + dtGF.Rows[I]["TrabajadorId"].ToString() + "," + dtGF.Rows[I]["TrabajadorTipoId"].ToString() + "," +
                        dtGF.Rows[I]["BeneficiarioId"].ToString() + "," + dtGF.Rows[I]["BeneficiarioTipoId"].ToString() + "," + dtGF.Rows[I]["Nombre1"].ToString() + "," + dtGF.Rows[I]["Nombre2"].ToString() + "," +
                        dtGF.Rows[I]["Apellido1"].ToString() + "," + dtGF.Rows[I]["Apellido2"].ToString() + "," +
                        dtGF.Rows[I]["FechaNacimiento"].ToString() + "," + dtGF.Rows[I]["IdGenero"].ToString() + "," + dtGF.Rows[I]["IdSisben"].ToString() + "," + dtGF.Rows[I]["IdPoblacionE"].ToString() + "," +
                        dtGF.Rows[I]["Direccion"].ToString() + "," + dtGF.Rows[I]["Dpto"].ToString() + "," + dtGF.Rows[I]["Ciudad"].ToString() + "," + dtGF.Rows[I]["IdZona"].ToString() + "," +
                        dtGF.Rows[I]["Telefono"].ToString() + "," + dtGF.Rows[I]["Celular"].ToString() + "," + dtGF.Rows[I]["Correo"].ToString() + "," + dtGF.Rows[I]["IdIps"].ToString() + "," +
                        dtGF.Rows[I]["IdParentesco"].ToString() + "," +
                        dtGF.Rows[I]["RazonSocial"].ToString() + "," +
                        dtGF.Rows[I]["EmpleadorId"].ToString() + "," + dtGF.Rows[I]["EmpleadorTipoId"].ToString() + "," + dtGF.Rows[I]["DireccionEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["DptoEmpresa"].ToString() + "," + dtGF.Rows[I]["CiudadEmpresa"].ToString() + "," + dtGF.Rows[I]["TelefonoEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["CelularEmpresa"].ToString() + "," + dtGF.Rows[I]["CorreoEmpresa"].ToString() + "," + dtGF.Rows[I]["FechaIngreso"].ToString() + "," +
                        dtGF.Rows[I]["IdOcupacion"].ToString() + "," + dtGF.Rows[I]["Salario"].ToString() + "," +
                        dtGF.Rows[I]["IdGeneroIdent"].ToString() + "," + dtGF.Rows[I]["SexoOtro"].ToString() + "," +
                        dtGF.Rows[I]["IdNacionalidad"].ToString() + "," + dtGF.Rows[I]["DptoLugar"].ToString() + "," +
                        dtGF.Rows[I]["CiudadLugar"].ToString() + "," + dtGF.Rows[I]["IdEtnia"].ToString() + "," +
                        dtGF.Rows[I]["ComunidadIndigena"].ToString() + "," + dtGF.Rows[I]["Discapacidad"].ToString() + "," +
                        dtGF.Rows[I]["Categoria"].ToString();

                    if (cDatos.EjecutarProcedimientoGeneralParametros(_sParametros, sSql))
                    {
                    }                                         
                }
                return true;

            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }

        return false;
    }

    //CONSULTA PRODUCCION DIGITADOR
    /// <summary>
    /// Buscar produccion.
    /// </summary>
    /// <param name="IdFun">Parámetro IdFun.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool BuscarProduccion(string IdFun)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdFun, "dbo.paBuscarProduccion"))
            {
                _dscaptura = cDatos.SetRespuesta;
                return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    //CONSULTA PRODUCCION VALIDADOR
    /// <summary>
    /// Buscar produccion validador.
    /// </summary>
    /// <param name="IdFun">Parámetro IdFun.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool BuscarProduccionValidador(string IdFun)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdFun, "dbo.paBuscarProduccionValidador"))
            {
                _dscaptura = cDatos.SetRespuesta;
                return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    //CONSULTA PRODUCCION VALIDADOR
    /// <summary>
    /// Dashboard captura.
    /// </summary>
    /// <param name="IdFun">Parámetro IdFun.</param>
    /// <param name="IdRol">Parámetro IdRol.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool DashboardCaptura(string IdFun,string IdRol)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdFun + "," + IdRol, "dbo.paDashboardCaptura"))
            {
                _dtDatos = cDatos.SetRespuesta.Tables[0];
                return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    /// <summary>

    /// Fecha futura captura.

    /// </summary>

    /// <param name="Fecha">Parámetro Fecha.</param>

    /// <param name="Opc">Parámetro Opc.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool FechaFuturaCaptura(string Fecha, Int16 Opc)
    {
        try
        {
            if (!cValida.ValidaFechaFutura(Fecha, Opc))
            {
                return false;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return true;
    }
    //CONSULTA PRODUCCION VALIDADOR
    /// <summary>
    /// Consulta produccion captura.
    /// </summary>
    /// <param name="FechaIni">Parámetro FechaIni.</param>
    /// <param name="FechaFin">Parámetro FechaFin.</param>
    /// <param name="CodigoAsesor">Parámetro CodigoAsesor.</param>
    /// <param name="sSql">Parámetro sSql.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaProduccionCaptura(string FechaIni, string FechaFin, string CodigoAsesor, string sSql)
    {
        try
        {
            _sParametros = FechaIni + "," + FechaFin + "," + CodigoAsesor;
            if (cDatos.EjecutarProcedimientoGeneralParametros(_sParametros, sSql))
            {
                _dtDatos = cDatos.SetRespuesta.Tables[0];
                return true;
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    /// <summary>

    /// Consulta fecha hoy.

    /// </summary>

    /// <returns>Resultado de la operación.</returns>

    public string ConsultaFechaHoy()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paRetornaFechaHoy"))
            {
                return cDatos.SetRespuesta.Tables[0].Rows[0]["hoy"].ToString();
            }
            else
            {
                _Mensaje = cDatos.Mensaje;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch (Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return string.Empty;
    }
}
#endregion
