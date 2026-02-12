using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.IO;


#region csLogic
/// <summary>
/// Summary description for csLogic
/// </summary>
public class csLogic
{
    private dalGeneral.Dal cDatos = new dalGeneral.Dal("CnBD");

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

    private DataSet _ds;
    public DataSet Ds
    {
        get
        {
            return _ds;
        }
    }
    private string sParametros = string.Empty;
	public csLogic()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    //CONSULTAR DEPARTAMENTOS
    /// <summary>
    /// Consulta departamentos.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaDepartamentos()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaDepartamentos"))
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

    //CONSULTAR DEPARTAMENTOS
    /// <summary>
    /// Consulta ciudad departamentos.
    /// </summary>
    /// <param name="sCodDpto">Parámetro sCodDpto.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaCiudadDepartamentos(string sCodDpto,Int16 IdRegimen)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(sCodDpto + "," + IdRegimen, "dbo.paConsultaCiudadesXDepartamento"))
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

    //CONSULTAR DEPARTAMENTOS
    /// <summary>
    /// Consulta departamentos lugar.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaDepartamentosLugar()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaDepartamentosLugar"))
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

    //CONSULTAR DEPARTAMENTOS
    /// <summary>
    /// Consulta ciudad departamentos lugar.
    /// </summary>
    /// <param name="sCodDpto">Parámetro sCodDpto.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaCiudadDepartamentosLugar(string sCodDpto)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(sCodDpto, "dbo.paConsultaCiudadesXDepartamentoLugar"))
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

    //CONSULTAR TIPOS DE DOCUMENTOS
    /// <summary>
    /// Consulta tipos documentos.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaTiposDocumentos()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaTipoDocumento"))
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

    //CONSULTAR IPS
    /// <summary>
    /// Consulta ips.
    /// </summary>
    /// <param name="Opc">Parámetro Opc.</param>
    /// <param name="CiudadId">Parámetro CiudadId.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaIps(Int16 Opc, string CiudadId, Int16 IdRegimen)
    {
        try
        {
            sParametros = Opc + "," + CiudadId + "," + IdRegimen;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paConsultaIps"))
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

    //CONSULTAR EMPRESAS
    /// <summary>
    /// Consulta servicio empresa.
    /// </summary>
    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>
    /// <param name="NoDocumento">Parámetro NoDocumento.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaServicioEmpresa(string TipoDocumento, string NoDocumento)
    {
        try
        {
            sParametros = TipoDocumento + "," + NoDocumento;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paConsultaEmpresa"))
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

    //CONSULTAR EMPRESAS AFE
    /// <summary>
    /// Consulta servicio empresa afe.
    /// </summary>
    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>
    /// <param name="NoDocumento">Parámetro NoDocumento.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaServicioEmpresaAFE(string TipoDocumento, string NoDocumento)
    {
        try
        {
            sParametros = TipoDocumento + "," + NoDocumento;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paConsultaEmpresaAFE"))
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

    //CONSULTAR COTIZANTE
    /// <summary>
    /// Consulta servicio cotizante.
    /// </summary>
    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>
    /// <param name="NoDocumento">Parámetro NoDocumento.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaServicioCotizante(string TipoDocumento, string NoDocumento)
    {
        try
        {
            sParametros = TipoDocumento + "," + NoDocumento;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paConsultaServicioCotizante"))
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
    //Crear PreAfiliacion Inclusion
    /// <summary>
    /// Crear pre afiliacion inclusion.
    /// </summary>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <param name="TipoSolicitud">Parámetro TipoSolicitud.</param>
    /// <param name="IdTipoDocumento">Parámetro IdTipoDocumento.</param>
    /// <param name="NumeroDocumento">Parámetro NumeroDocumento.</param>
    /// <param name="Dpto">Parámetro Dpto.</param>
    /// <param name="Ciudad">Parámetro Ciudad.</param>
    /// <param name="IdIps">Parámetro IdIps.</param>
    /// <param name="CantBeneficiario">Parámetro CantBeneficiario.</param>
    /// <param name="IdTipoDocumentoEmpleador">Parámetro IdTipoDocumentoEmpleador.</param>
    /// <param name="NumeroDocumentoEmpleador">Parámetro NumeroDocumentoEmpleador.</param>
    /// <param name="Soportes">Parámetro Soportes.</param>
    /// <param name="TipoAfiliacion">Parámetro TipoAfiliacion.</param>
    /// <param name="IdPoblacionE">Parámetro IdPoblacionE.</param>
    /// <param name="IdSisbenAfil">Parámetro IdSisbenAfil.</param>
    /// <param name="IdExepTraslado">Parámetro IdExepTraslado.</param>
    /// <param name="IdCausalExcep">Parámetro IdCausalExcep.</param>
    /// <param name="NoPaginas">Parámetro NoPaginas.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool CrearPreAfiliacionInclusion(string IdAsesor,string IdRegimen,string TipoSolicitud, string IdTipoDocumento,
        string NumeroDocumento,string Dpto,string Ciudad,string IdIps,string CantBeneficiario,string IdTipoDocumentoEmpleador,
        string NumeroDocumentoEmpleador, string Soportes, string TipoAfiliacion, string IdPoblacionE, 
        string IdSisbenAfil, string IdExepTraslado, string IdCausalExcep,int NoPaginas)
    {
        try
        {
            sParametros = IdAsesor + "," + IdRegimen + "," + TipoSolicitud + "," + IdTipoDocumento + "," +
                NumeroDocumento + "," + Dpto + "," + Ciudad + "," + IdIps + "," + CantBeneficiario + "," +
                IdTipoDocumentoEmpleador + "," + NumeroDocumentoEmpleador + "," + Soportes + "," + TipoAfiliacion + "," +
                IdPoblacionE + "," + IdSisbenAfil + "," + IdExepTraslado + "," + IdCausalExcep + "," + NoPaginas;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paCrearPreAfiliacionInclusion"))
            {
                //_dtDatos = cDatos.SetRespuesta.Tables[0];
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

    //CONSULTAR ANEXOS POR ASESOR
    /// <summary>
    /// Consulta anexos x asesor.
    /// </summary>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <param name="IdTipoSolicitud">Parámetro IdTipoSolicitud.</param>
    /// <param name="sWhere">Parámetro sWhere.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaAnexosXAsesor(string IdAsesor,string IdTipoSolicitud, string sWhere)
    {
        try
        {
            sParametros = IdAsesor + "," + IdTipoSolicitud + "," + sWhere;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paConsultaAnexosXAsesor"))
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

    // CONSULTAR NOMENCLATURA DIRECCION
    /// <summary>
    /// Consulta nomenclatura direccion.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaNomenclaturaDireccion()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paNomenclaturaDireccion"))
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


    //Crear PreAfiliacion Inclusion
    //public bool CrearPreReingreso(string IdAsesor, string IdRegimen, string TipoSolicitud, string IdTipoDocumento,
    //    string NumeroDocumento, string IBC, string FIngreso,string TipoCotizante, string IdTipoDocumentoEmpleador,
    //    string NumeroDocumentoEmpleador, string IdOcupacion, string sDireccion, string Telefono, string Celular, 
    //    string Dpto, string Ciudad, string sCorreo, string Soportes)
    //{
    //    try
    //    {
    //        sParametros = IdAsesor + "," + IdRegimen + "," + TipoSolicitud + "," + IdTipoDocumento + "," +
    //            NumeroDocumento + "," + IBC + "," + FIngreso + "," + TipoCotizante + "," + IdTipoDocumentoEmpleador + "," +
    //            NumeroDocumentoEmpleador + "," + IdOcupacion + "," + sDireccion + "," + Telefono + "," + Celular + "," +
    //            Dpto + "," + Ciudad + "," + sCorreo + "," + Soportes;
    //        if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCrearPreReingreso"))
    //        {
    //            //_dtDatos = cDatos.SetRespuesta.Tables[0];
    //            return true;
    //        }
    //        else
    //        {
    //            _Mensaje = cDatos.Mensaje;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        _Mensaje = ex.Message;
    //    }
    //    return false;
    //}

    //Crear PreAfiliacion Inclusion
    /// <summary>
    /// Crear pre reingreso.
    /// </summary>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <param name="TipoSolicitud">Parámetro TipoSolicitud.</param>
    /// <param name="IdTipoDocumento">Parámetro IdTipoDocumento.</param>
    /// <param name="NumeroDocumento">Parámetro NumeroDocumento.</param>
    /// <param name="IBC">Parámetro IBC.</param>
    /// <param name="FIngreso">Parámetro FIngreso.</param>
    /// <param name="TipoCotizante">Parámetro TipoCotizante.</param>
    /// <param name="IdTipoDocumentoEmpleador">Parámetro IdTipoDocumentoEmpleador.</param>
    /// <param name="NumeroDocumentoEmpleador">Parámetro NumeroDocumentoEmpleador.</param>
    /// <param name="IdOcupacion">Parámetro IdOcupacion.</param>
    /// <param name="sDireccion">Parámetro sDireccion.</param>
    /// <param name="Telefono">Parámetro Telefono.</param>
    /// <param name="Celular">Parámetro Celular.</param>
    /// <param name="Dpto">Parámetro Dpto.</param>
    /// <param name="Ciudad">Parámetro Ciudad.</param>
    /// <param name="sCorreo">Parámetro sCorreo.</param>
    /// <param name="Soportes">Parámetro Soportes.</param>
    /// <param name="IdIps">Parámetro IdIps.</param>
    /// <param name="CantBenef">Parámetro CantBenef.</param>
    /// <param name="SoporteTipoReingreso">Parámetro SoporteTipoReingreso.</param>
    /// <param name="TipoReingreso">Parámetro TipoReingreso.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool CrearPreReingreso(string IdAsesor, string IdRegimen, string TipoSolicitud, string IdTipoDocumento,
        string NumeroDocumento, string IBC, string FIngreso, string TipoCotizante, string IdTipoDocumentoEmpleador,
        string NumeroDocumentoEmpleador, string IdOcupacion, string sDireccion, string Telefono, string Celular,
        string Dpto, string Ciudad, string sCorreo, string Soportes, string IdIps,
        string CantBenef,string SoporteTipoReingreso,string TipoReingreso)
    {
        try
        {
            sParametros = IdAsesor + "," + IdRegimen + "," + TipoSolicitud + "," + IdTipoDocumento + "," +
                NumeroDocumento + "," + IBC + "," + FIngreso + "," + TipoCotizante + "," + IdTipoDocumentoEmpleador + "," +
                NumeroDocumentoEmpleador + "," + IdOcupacion + "," + sDireccion + "," + Telefono + "," + Celular + "," +
                Dpto + "," + Ciudad + "," + sCorreo + "," + Soportes + "," + IdIps + "," +
                CantBenef + "," + SoporteTipoReingreso + "," + TipoReingreso;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCrearPreReingreso"))
            {
                //_dtDatos = cDatos.SetRespuesta.Tables[0];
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

    //Crear Empresa
    /// <summary>
    /// Crear pre crear empresa.
    /// </summary>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <param name="TipoSolicitud">Parámetro TipoSolicitud.</param>
    /// <param name="IdTipoDocumento">Parámetro IdTipoDocumento.</param>
    /// <param name="NumeroDocumento">Parámetro NumeroDocumento.</param>
    /// <param name="DigitoV">Parámetro DigitoV.</param>
    /// <param name="RazonSocial">Parámetro RazonSocial.</param>
    /// <param name="Dpto">Parámetro Dpto.</param>
    /// <param name="Ciudad">Parámetro Ciudad.</param>
    /// <param name="Direccion">Parámetro Direccion.</param>
    /// <param name="Telefono">Parámetro Telefono.</param>
    /// <param name="Celular">Parámetro Celular.</param>
    /// <param name="IdActividad">Parámetro IdActividad.</param>
    /// <param name="IdARL">Parámetro IdARL.</param>
    /// <param name="Correo">Parámetro Correo.</param>
    /// <param name="IdTipoPersona">Parámetro IdTipoPersona.</param>
    /// <param name="IdTipoEmpleador">Parámetro IdTipoEmpleador.</param>
    /// <param name="IdClaseAportante">Parámetro IdClaseAportante.</param>
    /// <param name="Soportes">Parámetro Soportes.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool CrearPreCrearEmpresa(string IdAsesor, string IdRegimen, string TipoSolicitud, string IdTipoDocumento,
        string NumeroDocumento, string DigitoV, string RazonSocial, string Dpto, string Ciudad,
        string Direccion, string Telefono, string Celular, string IdActividad, string IdARL, string Correo, string IdTipoPersona, 
        string IdTipoEmpleador, string IdClaseAportante, string Soportes)
    {
        try
        {
            sParametros = IdAsesor + "," + IdRegimen + "," + TipoSolicitud + "," + IdTipoDocumento + "," +
                NumeroDocumento + "," + DigitoV + "," + RazonSocial + "," + Dpto + "," + Ciudad + "," + Direccion + "," +
                Telefono + "," + Celular + "," + IdActividad + "," + IdARL + "," + Correo + "," + IdTipoPersona + "," +
                IdTipoEmpleador + "," + IdClaseAportante + "," + Soportes;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCrearEmpresa"))
            {
                //_dtDatos = cDatos.SetRespuesta.Tables[0];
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

    /// Crear beneficiarios.

    /// </summary>

    /// <param name="IdMobility">Parámetro IdMobility.</param>

    /// <param name="IdTipoDocumento">Parámetro IdTipoDocumento.</param>

    /// <param name="NumeroDocumento">Parámetro NumeroDocumento.</param>

    /// <param name="IdParentesco">Parámetro IdParentesco.</param>

    private void CrearBeneficiarios(string IdMobility, string IdTipoDocumento,string NumeroDocumento,string IdParentesco)
    {
        sParametros = IdMobility + "," + IdTipoDocumento + "," + NumeroDocumento + "," + IdParentesco;
        cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCrearBeneficiarios");
       
    }
    //CONSULTAR OCUPACION
    /// <summary>
    /// Consulta ocupacion.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaOcupacion()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaOcupacion"))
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

    //Crear SAT
    /// <summary>
    /// Crear pre sat.
    /// </summary>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <param name="TipoSolicitud">Parámetro TipoSolicitud.</param>
    /// <param name="NoRadicadoSAT">Parámetro NoRadicadoSAT.</param>
    /// <param name="IdTipoDocumento">Parámetro IdTipoDocumento.</param>
    /// <param name="NumeroDocumentoAfiliado">Parámetro NumeroDocumentoAfiliado.</param>
    /// <param name="IdTipoDocumentoEmpleador">Parámetro IdTipoDocumentoEmpleador.</param>
    /// <param name="NumeroDocumentoEmpleador">Parámetro NumeroDocumentoEmpleador.</param>
    /// <param name="TipoCotizante">Parámetro TipoCotizante.</param>
    /// <param name="CantBeneficiario">Parámetro CantBeneficiario.</param>
    /// <param name="Dpto">Parámetro Dpto.</param>
    /// <param name="Ciudad">Parámetro Ciudad.</param>
    /// <param name="IdIps">Parámetro IdIps.</param>
    /// <param name="IdOcupacion">Parámetro IdOcupacion.</param>
    /// <param name="Soportes">Parámetro Soportes.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool CrearPreSAT(string IdAsesor, string IdRegimen, string TipoSolicitud, string NoRadicadoSAT, string IdTipoDocumento,
        string NumeroDocumentoAfiliado, string IdTipoDocumentoEmpleador, string NumeroDocumentoEmpleador,string TipoCotizante, 
        string CantBeneficiario,string Dpto, string Ciudad, string IdIps, string IdOcupacion, string Soportes)
    {
        try
        {
            sParametros = IdAsesor + "," + IdRegimen + "," + TipoSolicitud + "," + NoRadicadoSAT + "," + IdTipoDocumento + "," + 
                NumeroDocumentoAfiliado + "," + IdTipoDocumentoEmpleador + "," + NumeroDocumentoEmpleador + "," + 
                TipoCotizante + "," + CantBeneficiario + "," + Dpto + "," + Ciudad + "," + IdIps + "," + IdOcupacion + "," + Soportes;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCrearSAT"))
            {
                //_dtDatos = cDatos.SetRespuesta.Tables[0];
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

    //Crear Mobility

    /// <summary>

    /// Crear pre crear mobility.

    /// </summary>

    /// <param name="IdAsesor">Parámetro IdAsesor.</param>

    /// <param name="IdRegimen">Parámetro IdRegimen.</param>

    /// <param name="TipoSolicitud">Parámetro TipoSolicitud.</param>

    /// <param name="IdTipoDocumento">Parámetro IdTipoDocumento.</param>

    /// <param name="NumeroDocumento">Parámetro NumeroDocumento.</param>

    /// <param name="Direccion">Parámetro Direccion.</param>

    /// <param name="Telefono">Parámetro Telefono.</param>

    /// <param name="Celular">Parámetro Celular.</param>

    /// <param name="Correo">Parámetro Correo.</param>

    /// <param name="Dpto">Parámetro Dpto.</param>

    /// <param name="Ciudad">Parámetro Ciudad.</param>

    /// <param name="IdSisben">Parámetro IdSisben.</param>

    /// <param name="IdPoblacionE">Parámetro IdPoblacionE.</param>

    /// <param name="CantBenef">Parámetro CantBenef.</param>

    /// <param name="Soportes">Parámetro Soportes.</param>

    /// <param name="dtBeneficiarios">Parámetro dtBeneficiarios.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool CrearPreCrearMobility(string IdAsesor, string IdRegimen, string TipoSolicitud, string IdTipoDocumento,
        string NumeroDocumento, string Direccion, string Telefono, string Celular, string Correo, string Dpto, string Ciudad, 
        string IdSisben, string IdPoblacionE, string CantBenef, string Soportes,DataTable dtBeneficiarios)
    {
        try
        {
            string IdMobility = "0";
            sParametros = IdAsesor + "," + IdRegimen + "," + TipoSolicitud + "," + IdTipoDocumento + "," +
                NumeroDocumento + "," + Direccion + "," + Telefono + "," + Celular + "," + Correo + "," +
                Dpto + "," + Ciudad + "," + IdSisben + "," + IdPoblacionE + "," + CantBenef + "," + Soportes;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCrearMobility"))
            {
                if (dtBeneficiarios != null)
                {
                    IdMobility = cDatos.SetRespuesta.Tables[0].Rows[0]["IdMobility"].ToString();
                    foreach (DataRow dtRow in dtBeneficiarios.Rows)
                    {
                        CrearBeneficiarios(IdMobility, dtRow["IdTipoIdentificacion"].ToString(),
                                dtRow["NumeroIdentificacion"].ToString(), dtRow["IdParentesco"].ToString());
                    }
                }
               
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

    //CONSULTAR ANEXOS POR ASESOR
    /// <summary>
    /// Consulta anexos x tipo solicitud.
    /// </summary>
    /// <param name="IdTipoSolicitud">Parámetro IdTipoSolicitud.</param>
    /// <param name="sWhere">Parámetro sWhere.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaAnexosXTipoSolicitud(string IdTipoSolicitud, string sWhere)
    {
        try
        {
            sParametros = IdTipoSolicitud  + "," + sWhere;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paConsultaAnexosXTipoSolicitud"))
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

    /// <summary>

    /// Create csv file.

    /// </summary>

    /// <param name="dt">Parámetro dt.</param>

    /// <param name="sfilename">Parámetro sfilename.</param>

    /// <param name="strFilePath">Parámetro strFilePath.</param>

    /// <param name="Columns">Parámetro Columns.</param>

    /// <returns>Resultado de la operación.</returns>

    public string CreateCSVFile(DataTable dt, string sfilename, string strFilePath, bool Columns)
    {
        StreamWriter sw = new StreamWriter(strFilePath + sfilename, false);
        int iColCount = dt.Columns.Count;

        if (Columns)
        {
            // Escribiendo las Columnas del DataTable.
            for (int i = 0; i < iColCount; i++)
            {
                sw.Write(dt.Columns[i]);
                if (i < iColCount - 1)
                {
                    sw.Write("|");
                }
            }

            sw.Write(sw.NewLine);
        }

        foreach (DataRow dr in dt.Rows)
        {
            for (int i = 0; i < iColCount; i++)
            {
                if (!Convert.IsDBNull(dr[i]))
                {
                    sw.Write(dr[i].ToString());
                }

                if (i < iColCount - 1)
                {
                    sw.Write("|");
                }
            }
            sw.Write(sw.NewLine);
        }
        sw.Close();

        return strFilePath + sfilename;

    }

    //CONSULTAR ARL
    /// <summary>
    /// Consulta arl.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaARL()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaARL"))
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

    //CONSULTAR ARL - AFP
    /// <summary>
    /// Administradoras.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool Administradoras()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paAdministradoras"))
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

    //CONSULTAR POBLACION ESPECIAL
    /// <summary>
    /// Consulta poblacion especial.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaPoblacionEspecial()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaPoblacionEsp"))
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

    //CONSULTAR SISBEN
    /// <summary>
    /// Consulta sisben.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaSisben()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaSisben"))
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

    //CONSULTAR SISBEN
    /// <summary>
    /// Consulta sisben x tipo afiliacion.
    /// </summary>
    /// <param name="TipoAfiliacion">Parámetro TipoAfiliacion.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaSisbenXTipoAfiliacion(string TipoAfiliacion)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(TipoAfiliacion,"dbo.paConsultaSisbenXTipoAfiliacion"))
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

    //CONSULTAR PARENTESCO
    /// <summary>
    /// Consulta parentesco.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaParentesco()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaParentesco"))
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

    //CONSULTAR PARENTESCO POR TIPO DE DOCUMENTO
    /// <summary>
    /// Consulta parentesco.
    /// </summary>
    /// <param name="IdTipo">Parámetro IdTipo.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaParentesco(int IdTipo)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdTipo.ToString(), "dbo.paConsultaParentescoCaptura"))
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

    //CONSULTAR ANEXOS POR ASESOR
    /// <summary>
    /// Ver grupo familiar.
    /// </summary>
    /// <param name="IdMovility">Parámetro IdMovility.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool VerGrupoFamiliar(string IdMovility)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdMovility, "dbo.paVerGrupoFamiliar"))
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

    //INFORME DIRECTOR COMERCIAL
    /// <summary>
    /// Informe director comercial.
    /// </summary>
    /// <param name="TipoSolicitud">Parámetro TipoSolicitud.</param>
    /// <param name="FechaRadicacionIni">Parámetro FechaRadicacionIni.</param>
    /// <param name="FechaRadicacionFin">Parámetro FechaRadicacionFin.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool InformeDirectorComercial(string TipoSolicitud,string FechaRadicacionIni, string FechaRadicacionFin)
    {
        try
        {
            sParametros = TipoSolicitud + "," + FechaRadicacionIni + "," + FechaRadicacionFin;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paInformeDirectorComercial"))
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

    /// Procesar radicados.

    /// </summary>

    /// <param name="IdFun">Parámetro IdFun.</param>

    /// <param name="sSql">Parámetro sSql.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ProcesarRadicados(int IdFun, string sSql)
    {
        //string sSP = string.Empty;
        try
        {

            if (cDatos.EjecutarProcedimientoGeneralParametros(IdFun.ToString(), sSql))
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

    /// Procesar usuarios.

    /// </summary>

    /// <param name="sParametros">Parámetro sParametros.</param>

    /// <param name="sSql">Parámetro sSql.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ProcesarUsuarios(string sParametros, string sSql)
    {
        try
        {

            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, sSql))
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

    /// Consulta zonal.

    /// </summary>

    /// <returns>Resultado de la operación.</returns>

    public bool ConsultaZonal()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("Dbo.paConsultaZonal"))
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

    /// Tablero gerente.

    /// </summary>

    /// <returns>Resultado de la operación.</returns>

    public bool TableroGerente()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("Dbo.paTableroGerente"))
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

    /// <summary>

    /// Gestion asesores.

    /// </summary>

    /// <param name="IdEstado">Parámetro IdEstado.</param>

    /// <param name="IdRol">Parámetro IdRol.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool GestionAsesores(int IdEstado, string IdRol)
    {
        try
        {
            sParametros = IdEstado + "," + IdRol;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "Dbo.paGestionAsesores"))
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

    /// Consulta tablas.

    /// </summary>

    /// <param name="IdRol">Parámetro IdRol.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ConsultaTablas(string IdRol)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdRol,"Dbo.paConsultaTablas"))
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

    public System.String EncryptPassword(System.String sPassword)
    {
        System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();
        System.Security.Cryptography.MD5CryptoServiceProvider md5Hasher = new System.Security.Cryptography.MD5CryptoServiceProvider();
        System.Byte[] hashedBytes;
        hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(sPassword));
        return System.BitConverter.ToString(hashedBytes);
    }

    /// <summary>

    /// Operacion asesores.

    /// </summary>

    /// <param name="Opc">Parámetro Opc.</param>

    /// <param name="IdAsesor">Parámetro IdAsesor.</param>

    /// <param name="CodigoAsesor">Parámetro CodigoAsesor.</param>

    /// <param name="DocumentoIdentidad">Parámetro DocumentoIdentidad.</param>

    /// <param name="NombreAsesorComercial">Parámetro NombreAsesorComercial.</param>

    /// <param name="Estado">Parámetro Estado.</param>

    /// <param name="Email">Parámetro Email.</param>

    /// <param name="Regimen">Parámetro Regimen.</param>

    /// <param name="IdRol">Parámetro IdRol.</param>

    /// <param name="IdRegional">Parámetro IdRegional.</param>

    /// <param name="IdZonal">Parámetro IdZonal.</param>

    /// <param name="OficinaBase">Parámetro OficinaBase.</param>

    /// <param name="IdCargo">Parámetro IdCargo.</param>

    /// <param name="IdTipoDocumento">Parámetro IdTipoDocumento.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool OperacionAsesores(Int16 Opc,Int64 IdAsesor,string CodigoAsesor, string DocumentoIdentidad,
            string NombreAsesorComercial,Int16 Estado,string Email,Int16 Regimen,Int16 IdRol,int IdRegional,
            int IdZonal,string OficinaBase,int IdCargo,int IdTipoDocumento)
    {
        try
        {
            string sClave = EncryptPassword(CodigoAsesor);
            sParametros = Opc + "," + IdAsesor + "," + CodigoAsesor + "," + DocumentoIdentidad + "," +
                    NombreAsesorComercial + "," + Estado + "," + Email + "," + Regimen + "," + IdRol + "," + IdRegional + "," +
                    IdZonal + "," + OficinaBase + "," + IdCargo + "," + IdTipoDocumento + "," + sClave;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "Dbo.paOperacionAsesores"))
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

    /// <summary>

    /// Change.

    /// </summary>

    /// <param name="IdAsesor">Parámetro IdAsesor.</param>

    /// <param name="Clave">Parámetro Clave.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool Change(int IdAsesor,string Clave)
    {
        try
        {
            sParametros = IdAsesor + "," + EncryptPassword(Clave);
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "Dbo.paChange"))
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

    /// <summary>

    /// Pa change firts.

    /// </summary>

    /// <param name="IdAsesor">Parámetro IdAsesor.</param>

    /// <param name="Clave">Parámetro Clave.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool paChangeFirts(int IdAsesor, string Clave)
    {
        try
        {
            sParametros = IdAsesor + "," + EncryptPassword(Clave);
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "Dbo.paChangeFirts"))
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


    //CONSULTAR TABLA NACIONALIDAD
    /// <summary>
    /// Consulta nacionalidad.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaNacionalidad()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaNacionalidad"))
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

    //GRUPO FAMILIAR AFILEMPRESA
    /// <summary>
    /// Afilxempresa gf.
    /// </summary>
    /// <param name="TipoDocumento">Parámetro TipoDocumento.</param>
    /// <param name="DocumentoId">Parámetro DocumentoId.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool AfilxempresaGF(string TipoDocumento, string DocumentoId)
    {
        try
        {
            sParametros = TipoDocumento + "," + DocumentoId;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paAfilxempresaGF"))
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

    //
    /// <summary>
    /// Validar recordar password.
    /// </summary>
    /// <param name="CodigoAsesor">Parámetro CodigoAsesor.</param>
    /// <param name="Email">Parámetro Email.</param>
    /// <param name="IdRol">Parámetro IdRol.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidarRecordarPassword(string CodigoAsesor,string Email,Int16 IdRol)
    {
        try
        {
            sParametros = CodigoAsesor + "," + Email + "," + IdRol;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paValidarRecordarPassword"))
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

    //
    /// <summary>
    /// Valida code email.
    /// </summary>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <param name="code">Parámetro code.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidaCodeEmail(string IdAsesor, string code)
    {
        try
        {
            sParametros = IdAsesor + "," + code;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaCodeEmail"))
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
}
#endregion
