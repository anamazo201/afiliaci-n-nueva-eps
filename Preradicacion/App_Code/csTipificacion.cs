using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;


#region csTipificacion
/// <summary>
/// Descripción breve de csTipificacion
/// </summary>
public class csTipificacion
{
    private dalGeneral.Dal cDatos = new dalGeneral.Dal("CnBD");
    string sParametros = string.Empty;

    public csTipificacion()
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

    private DataTable _dt;
    public DataTable Dt
    {
        get  {return _dt; }
    }

    private DataSet _ds;
    public DataSet Ds
    {
        get { return _ds; }

    }
    //CONSULTAR DEPARTAMENTOS
    /// <summary>
    /// Tipo documental.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <param name="CodigoDocumental">Parámetro CodigoDocumental.</param>
    /// <param name="Regimen">Parámetro Regimen.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool TipoDocumental(Int64 IdProduccion, int CodigoDocumental,int Regimen)
    {
        try
        {
            string sParametros = IdProduccion + "," + CodigoDocumental + "," + Regimen;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paTipoDocumental"))
            {
                _ds = cDatos.SetRespuesta;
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

    //CONSULTA PRODUCCION TIPIFICADOR
    /// <summary>
    /// Buscar produccion tipificador.
    /// </summary>
    /// <param name="IdFun">Parámetro IdFun.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool BuscarProduccionTipificador(string IdFun)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdFun, "dbo.paBuscarProduccionTipificador"))
            {
                _ds = cDatos.SetRespuesta;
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

    //CREAR TIPIFICACION
    /// <summary>
    /// Crear tipificacion.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <param name="IdDetallePag">Parámetro IdDetallePag.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <param name="CodigoDocumental">Parámetro CodigoDocumental.</param>
    /// <param name="NoDocumento">Parámetro NoDocumento.</param>
    /// <param name="IdFun">Parámetro IdFun.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool CrearTipificacion(Int64 IdProduccion,Int64 IdDetallePag,int IdRegimen, int CodigoDocumental,
                string NoDocumento, int IdFun)
    {
        try
        {
            sParametros = IdProduccion + "," + IdDetallePag + "," + IdRegimen + "," + CodigoDocumental 
                    + "," + NoDocumento + "," + IdFun;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCrearTipificacion"))
            {
                _ds = cDatos.SetRespuesta;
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

    //VALIDA TIPIFICACION
    /// <summary>
    /// Valida tipificacion.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <param name="TipoCotizante">Parámetro TipoCotizante.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidaTipificacion(Int64 IdProduccion, int IdRegimen, int TipoCotizante)
    {
        try
        {
            sParametros = IdProduccion + "," + IdRegimen + "," + TipoCotizante;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaTipificacion"))
            {
                _ds = cDatos.SetRespuesta;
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

    //ACTUALIZAR ESTADO TIPIFICACION
    /// <summary>
    /// Actualiza proceso tipificacion.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ActualizaProcesoTipificacion(Int64 IdProduccion)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdProduccion.ToString(), "dbo.paActualizaProcesoTipificacion"))
            {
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

    //CONSULTAR IDDETALLE PAGINA AL DAR SEGUIENTE O ATRAS
    /// <summary>
    /// Consulta tipi x detalle.
    /// </summary>
    /// <param name="IdDetallePag">Parámetro IdDetallePag.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaTipiXDetalle(Int64 IdDetallePag)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdDetallePag.ToString(), "dbo.paConsultaTipiXDetalle"))
            {
                _dt = cDatos.SetRespuesta.Tables[0];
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

    //CREAR OTRO DETALLE MANUAL DEL FORMULARIO, CUANDO NO EXISTEN EN EL DOCUMENTO

    /// <summary>

    /// Inserta detalle tipificacion.

    /// </summary>

    /// <param name="IdProduccion">Parámetro IdProduccion.</param>

    /// <param name="NombreCarpeta">Parámetro NombreCarpeta.</param>

    /// <param name="NoFormulario">Parámetro NoFormulario.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool InsertaDetalleTipificacion(Int64 IdProduccion, string NombreCarpeta, string NoFormulario)
    {
        try
        {
            sParametros = IdProduccion + "," + NombreCarpeta + "," + NoFormulario;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paInsertaDetalleTipificacion"))
            {
                _dt = cDatos.SetRespuesta.Tables[0];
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
}
#endregion
