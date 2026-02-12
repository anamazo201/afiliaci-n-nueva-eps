using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;


#region csAFE
/// <summary>
/// Descripción breve de csAFE
/// </summary>
public class csAFE
{
    private dalGeneral.Dal cDatos = new dalGeneral.Dal("CnBD");
    private string sParametros = string.Empty;

    public csAFE()
    {
    }

    private string _Mensaje = string.Empty;
    public string Mensaje
    {
        get { return _Mensaje; }
    }

    private DataSet _dsdatos = new DataSet();
    public DataSet DsDatos
    {
        set { _dsdatos = value; }
        get { return _dsdatos; }
    }

    private DataTable _dtDatos;
    public DataTable DtDatos
    {
        get
        {
            return _dtDatos;
        }
    }


    /// <summary>


    /// Validar formato fecha.


    /// </summary>


    /// <param name="sFecha">Parámetro sFecha.</param>


    /// <returns>Resultado de la operación.</returns>


    public bool ValidarFormatoFecha(string sFecha)
    {
        // Paso 1: Validar formato usando regex
        string pattern = @"^([0]?[1-9]|[1-2][0-9]|[3][0-1])/([0]?[1-9]|[1][0-2])/([1-3][0-9][0-9][0-9])$";
        if (!Regex.IsMatch(sFecha, pattern))
            return false;

        // Paso 2: Validar existencia real de la fecha
        DateTime dt;
        bool esValida = DateTime.TryParseExact(
            sFecha, "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out dt);

        return esValida;
    }

    /// <summary>

    /// Crear solicitu afe.

    /// </summary>

    /// <param name="IdAsesor">Parámetro IdAsesor.</param>

    /// <param name="TipoSolicitud">Parámetro TipoSolicitud.</param>

    /// <param name="IdEstadoSolicitud">Parámetro IdEstadoSolicitud.</param>

    /// <param name="NoFormularioTmp">Parámetro NoFormularioTmp.</param>

    /// <param name="BeneficiarioId">Parámetro BeneficiarioId.</param>

    /// <param name="BeneficiarioTipoId">Parámetro BeneficiarioTipoId.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool CrearSolicituAFE(string IdAsesor, string TipoSolicitud,
            Int16 IdEstadoSolicitud, string NoFormularioTmp, 
            string BeneficiarioId, string BeneficiarioTipoId)
    {
        try
        {
            sParametros = IdAsesor + "," + TipoSolicitud + "," + IdEstadoSolicitud + "," + 
                NoFormularioTmp + "," + BeneficiarioId + "," + BeneficiarioTipoId;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "Dbo.paCrearSolicituAFE"))
            {
                _dtDatos = cDatos.SetRespuesta.Tables[0];
                return true;
            }
        }
        // Captura de excepción: idealmente registrar detalle técnico y retornar mensaje controlado.
        catch(Exception ex)
        {
            _Mensaje = ex.Message;
        }
        return false;
    }

    /// <summary>

    /// Crear grupo familiar afe.

    /// </summary>

    /// <param name="dtGF">Parámetro dtGF.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool CrearGrupoFamiliarAFE(DataTable dtGF)
    {
        string sSql;
        string _sParametros;
        try
        {
            sSql = "dbo.paGrupoFamiliarAFE";
            //sSql = "dbo.paGrupoFamiliarAFE_Copia";
            if (dtGF.Rows.Count > 0)
            {
                for (int I = 0; I <= Convert.ToInt32(dtGF.Rows.Count) - 1; I++)
                {
                    _sParametros = dtGF.Rows[I]["IdProduccion"].ToString() + "," +
                        dtGF.Rows[I]["FechaSolicitud"].ToString() + "," +
                        dtGF.Rows[I]["TipoTramite"].ToString() + "," +
                        dtGF.Rows[I]["TipoAfiliacion"].ToString() + "," +
                        dtGF.Rows[I]["TipoRegimen"].ToString() + "," +
                        dtGF.Rows[I]["ContribucionSoli"].ToString() + "," +
                        dtGF.Rows[I]["TipoAfiliado"].ToString() + "," +
                        dtGF.Rows[I]["TipoCotizante"].ToString() + "," +
                        dtGF.Rows[I]["Codigo"].ToString() + "," +
                        //dtGF.Rows[I]["NombreAsesor"].ToString() + "," +

                        dtGF.Rows[I]["TipoBeneficiario"].ToString() + "," + dtGF.Rows[I]["TrabajadorId"].ToString() + "," + dtGF.Rows[I]["TrabajadorTipoId"].ToString() + "," +
                        dtGF.Rows[I]["BeneficiarioId"].ToString() + "," + dtGF.Rows[I]["BeneficiarioTipoId"].ToString() + "," + dtGF.Rows[I]["Nombre1"].ToString() + "," + dtGF.Rows[I]["Nombre2"].ToString() + "," +
                        dtGF.Rows[I]["Apellido1"].ToString() + "," + dtGF.Rows[I]["Apellido2"].ToString() + "," +
                        dtGF.Rows[I]["FechaNacimiento"].ToString() + "," +
                        dtGF.Rows[I]["IdGenero"].ToString() + "," +
                        dtGF.Rows[I]["IdGeneroIdent"].ToString() + "," +
                        dtGF.Rows[I]["SexoOtro"].ToString() + "," +
                        dtGF.Rows[I]["IdNacionalidad"].ToString() + "," +
                        dtGF.Rows[I]["DptoLugar"].ToString() + "," +
                        dtGF.Rows[I]["CiudadLugar"].ToString() + "," +

                        dtGF.Rows[I]["P1"].ToString() + "," +
                        dtGF.Rows[I]["P2"].ToString() + "," +
                        dtGF.Rows[I]["P3"].ToString() + "," +
                        dtGF.Rows[I]["P4"].ToString() + "," +
                        dtGF.Rows[I]["P5"].ToString() + "," +
                        dtGF.Rows[I]["P6"].ToString() + "," +
                        dtGF.Rows[I]["P7"].ToString() + "," +
                        dtGF.Rows[I]["P8"].ToString() + "," +

                        dtGF.Rows[I]["IdEtnia"].ToString() + "," +
                        dtGF.Rows[I]["ComunidadIndigena"].ToString() + "," +
                        dtGF.Rows[I]["Discapacidad"].ToString() + "," +
                        dtGF.Rows[I]["Categoria"].ToString() + "," +
                        dtGF.Rows[I]["Telefono"].ToString() + "," +
                        dtGF.Rows[I]["Celular"].ToString() + "," +
                        dtGF.Rows[I]["Correo"].ToString() + "," +
                        dtGF.Rows[I]["TieneEncuestaSisben"].ToString() + "," +

                        dtGF.Rows[I]["ClasificacionSisben"].ToString() + "," +
                        dtGF.Rows[I]["NivelClasificacionSisben"].ToString() + "," +
                        dtGF.Rows[I]["GrupoClasificacionSisben"].ToString() + "," +
                        dtGF.Rows[I]["IdPoblacionE"].ToString() + "," +
                        dtGF.Rows[I]["Direccion"].ToString() + "," +
                        dtGF.Rows[I]["Dpto"].ToString() + "," +
                        dtGF.Rows[I]["Ciudad"].ToString() + "," +
                        dtGF.Rows[I]["IdZona"].ToString() + "," +
                        dtGF.Rows[I]["LocalidadComuna"].ToString() + "," +
                        dtGF.Rows[I]["IdIps"].ToString() + "," +
                        dtGF.Rows[I]["IdParentesco"].ToString() + "," +
                        dtGF.Rows[I]["IdArl"].ToString() + "," +
                        dtGF.Rows[I]["IdAfp"].ToString() + "," +
                        dtGF.Rows[I]["Salario"].ToString() + "," +
                        dtGF.Rows[I]["TarifaCont"].ToString() + "," +
                        dtGF.Rows[I]["RazonSocial"].ToString() + "," +
                        dtGF.Rows[I]["EmpleadorId"].ToString() + "," +
                        dtGF.Rows[I]["EmpleadorTipoId"].ToString() + "," +
                        dtGF.Rows[I]["DireccionEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["DptoEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["CiudadEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["TelefonoEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["CelularEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["CorreoEmpresa"].ToString() + "," +
                        dtGF.Rows[I]["FechaIngreso"].ToString() + "," +
                        dtGF.Rows[I]["RutaArchivos"].ToString() + "," +
                        dtGF.Rows[I]["ReplicarDC"].ToString() + "," +
                        dtGF.Rows[I]["N7"].ToString() + "," +
                        dtGF.Rows[I]["N9"].ToString() + "," +

                        dtGF.Rows[I]["Aut69"].ToString() + "," +
                        dtGF.Rows[I]["Aut70"].ToString() + "," +
                        dtGF.Rows[I]["Aut71"].ToString() + "," +
                        dtGF.Rows[I]["Aut72"].ToString() + "," +
                        dtGF.Rows[I]["Aut73"].ToString() + "," +
                        dtGF.Rows[I]["Aut74"].ToString() + "," +
                        dtGF.Rows[I]["Aut75"].ToString() + "," +
                        dtGF.Rows[I]["Aut76"].ToString() + "," +
                        dtGF.Rows[I]["Aut77"].ToString() + "," +
                        dtGF.Rows[I]["Aut78"].ToString() + "," +
                        dtGF.Rows[I]["TrasladoMismoReg"].ToString() + "," +
                        dtGF.Rows[I]["TrasladoDifeReg"].ToString() + "," +
                        dtGF.Rows[I]["EpsAnterior"].ToString() + "," +
                        dtGF.Rows[I]["FInicioConvivencia"].ToString() + "," +

                        dtGF.Rows[I]["ViviendaPropia"].ToString() + "," +
                        dtGF.Rows[I]["PAgropecuario"].ToString() + "," +
                        dtGF.Rows[I]["NEscolaridad"].ToString() + "," +
                        dtGF.Rows[I]["PosicionOcupacional"].ToString() + "," +
                        dtGF.Rows[I]["FInicioContrato"].ToString() + "," +
                        dtGF.Rows[I]["AplicaUPC"].ToString() + "," +
                        dtGF.Rows[I]["ValorUpc"].ToString() + "," +
                        dtGF.Rows[I]["FechaNovedad"].ToString() + "," +
                        dtGF.Rows[I]["TipoAfiliacionBD"].ToString() + "," +
                        dtGF.Rows[I]["CausaExcepcion"].ToString() + "," +
                        dtGF.Rows[I]["CategoriaUpc"].ToString() + "," +
                        dtGF.Rows[I]["VObservacionInternoMed"].ToString();
                    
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

    /// <summary>
    /// Activa o desactiva la obligación visual y de validación para un campo.
    /// </summary>
    /// <param name="litAster">Literal que contiene el asterisco (runat=server)</param>
    /// <param name="validator">RequiredFieldValidator u otro validator server control</param>
    /// <param name="required">true = obligatorio</param>
    public void SetFieldRequired(System.Web.UI.WebControls.Literal litAster,
            System.Web.UI.WebControls.BaseValidator validator, bool required)
    {
        if (litAster != null)
        {
            // Si required => mostramos el asterisco, si no => ocultarlo (d-none)
            if (required)
                litAster.Text = "<span class='text-danger text-xs'>*</span>";
            else
                litAster.Text = "<span class='text-danger text-xs d-none'>*</span>";
        }

        if (validator != null)
        {
            validator.Enabled = required;
            // Si lo desactivamos, limpiamos el estado para que no quede mensaje
            if (!required)
            {
                validator.IsValid = true;
            }
        }
    }

    /// <summary>

    /// Datos afiliacion electronica.

    /// </summary>

    /// <returns>Resultado de la operación.</returns>

    public DataTable DatosAfiliacionElectronica()
    {
        DataTable _dtcaptura = new DataTable();
        _dtcaptura.Columns.Add("IdProduccion", typeof(string));
        _dtcaptura.Columns.Add("TipoTramite", typeof(string));
        _dtcaptura.Columns.Add("TipoAfiliacion", typeof(string));
        _dtcaptura.Columns.Add("TipoRegimen", typeof(string));
        _dtcaptura.Columns.Add("ContribucionSoli", typeof(string));
        _dtcaptura.Columns.Add("TipoAfiliado", typeof(string));
        _dtcaptura.Columns.Add("TipoCotizante", typeof(string));
        _dtcaptura.Columns.Add("Codigo", typeof(string));
        _dtcaptura.Columns.Add("TipoAfiliacionBD", typeof(string));

        _dtcaptura.Columns.Add("FechaSolicitud", typeof(string));
                
        _dtcaptura.Columns.Add("TipoBeneficiario", typeof(string));
        _dtcaptura.Columns.Add("TrabajadorId", typeof(string));
        _dtcaptura.Columns.Add("TrabajadorTipoId", typeof(string));
        _dtcaptura.Columns.Add("BeneficiarioId", typeof(string));
        _dtcaptura.Columns.Add("BeneficiarioTipoId", typeof(string));
        _dtcaptura.Columns.Add("BeneficiarioTipoIdCodigo", typeof(string));
        _dtcaptura.Columns.Add("Nombre1", typeof(string));
        _dtcaptura.Columns.Add("Nombre2", typeof(string));
        _dtcaptura.Columns.Add("Apellido1", typeof(string));
        _dtcaptura.Columns.Add("Apellido2", typeof(string));
        _dtcaptura.Columns.Add("FechaNacimiento", typeof(string));
        _dtcaptura.Columns.Add("IdGenero", typeof(string));
        _dtcaptura.Columns.Add("IdGeneroIdent", typeof(string));
        _dtcaptura.Columns.Add("SexoOtro", typeof(string));
        _dtcaptura.Columns.Add("IdNacionalidad", typeof(string));
        _dtcaptura.Columns.Add("Nacionalidad", typeof(string));     //Nombre
        _dtcaptura.Columns.Add("IdPais", typeof(string));
        _dtcaptura.Columns.Add("Pais", typeof(string));             //Nombre
        _dtcaptura.Columns.Add("DptoLugar", typeof(string));
        _dtcaptura.Columns.Add("DepartamentoLugar", typeof(string)); //Nombre
        _dtcaptura.Columns.Add("CiudadLugar", typeof(string));
        _dtcaptura.Columns.Add("MunicipioLugar", typeof(string));   //Nombre

        _dtcaptura.Columns.Add("P1", typeof(string));
        _dtcaptura.Columns.Add("P2", typeof(string));
        _dtcaptura.Columns.Add("P3", typeof(string));
        _dtcaptura.Columns.Add("P4", typeof(string));
        _dtcaptura.Columns.Add("P5", typeof(string));
        _dtcaptura.Columns.Add("P6", typeof(string));
        _dtcaptura.Columns.Add("P7", typeof(string));
        _dtcaptura.Columns.Add("P8", typeof(string));

        _dtcaptura.Columns.Add("IdEtnia", typeof(string));
        _dtcaptura.Columns.Add("ComunidadIndigena", typeof(string));
        _dtcaptura.Columns.Add("Discapacidad", typeof(string));
        _dtcaptura.Columns.Add("Categoria", typeof(string));
        _dtcaptura.Columns.Add("Telefono", typeof(string));
        _dtcaptura.Columns.Add("Celular", typeof(string));
        _dtcaptura.Columns.Add("Correo", typeof(string));

        _dtcaptura.Columns.Add("TieneEncuestaSisben", typeof(string));
        _dtcaptura.Columns.Add(/*"IdSisben"*/"ClasificacionSisben", typeof(string));
        _dtcaptura.Columns.Add("NivelClasificacionSisben", typeof(string));  //Nivel
        _dtcaptura.Columns.Add("GrupoClasificacionSisben", typeof(string));  //Grupo

        _dtcaptura.Columns.Add("IdPoblacionE", typeof(string));
        _dtcaptura.Columns.Add("CodigoPoblacionE", typeof(string));
        _dtcaptura.Columns.Add("Direccion", typeof(string));
        _dtcaptura.Columns.Add("Dpto", typeof(string));
        _dtcaptura.Columns.Add("DepartamentoContacto", typeof(string)); //Nombre
        _dtcaptura.Columns.Add("Ciudad", typeof(string));
        _dtcaptura.Columns.Add("MunicipioContacto", typeof(string));    //Nombre
        _dtcaptura.Columns.Add("IdZona", typeof(string));
        _dtcaptura.Columns.Add("LocalidadComuna", typeof(string));
        _dtcaptura.Columns.Add("IdIps", typeof(string));
        _dtcaptura.Columns.Add("CodigoIps", typeof(string));
        _dtcaptura.Columns.Add("IdParentesco", typeof(string));
        _dtcaptura.Columns.Add("Parentesco", typeof(string));
        _dtcaptura.Columns.Add("IdArl", typeof(string));
        _dtcaptura.Columns.Add("Arl", typeof(string));                  //Nombre
        _dtcaptura.Columns.Add("IdAfp", typeof(string));
        _dtcaptura.Columns.Add("Afp", typeof(string));                  //Nombre
        _dtcaptura.Columns.Add("Salario", typeof(string));
        _dtcaptura.Columns.Add("TarifaCont", typeof(string));

        _dtcaptura.Columns.Add("RazonSocial", typeof(string));
        _dtcaptura.Columns.Add("EmpleadorId", typeof(string));
        _dtcaptura.Columns.Add("EmpleadorTipoId", typeof(string));
        _dtcaptura.Columns.Add("DireccionEmpresa", typeof(string));
        _dtcaptura.Columns.Add("DptoEmpresa", typeof(string));
        _dtcaptura.Columns.Add("CiudadEmpresa", typeof(string));

        _dtcaptura.Columns.Add("NombreDptoEmp", typeof(string));
        _dtcaptura.Columns.Add("NombreCiudadEmp", typeof(string));

        _dtcaptura.Columns.Add("TelefonoEmpresa", typeof(string));
        _dtcaptura.Columns.Add("CelularEmpresa", typeof(string));
        _dtcaptura.Columns.Add("CorreoEmpresa", typeof(string));
        _dtcaptura.Columns.Add("FechaIngreso", typeof(string));
        _dtcaptura.Columns.Add("IdOcupacion", typeof(string));
        _dtcaptura.Columns.Add("RutaArchivos", typeof(string));
        _dtcaptura.Columns.Add("ReplicarDC", typeof(string));//Replicar datos de contacto
        _dtcaptura.Columns.Add("RadicadoTmp", typeof(string));//No.Radicado generado temporalmente
        _dtcaptura.Columns.Add("IdAsesor", typeof(string));
        _dtcaptura.Columns.Add("NombreAsesor", typeof(string));
        _dtcaptura.Columns.Add("RutaArchivosBD", typeof(string));
        //Novedades
        _dtcaptura.Columns.Add("N7", typeof(string));
        _dtcaptura.Columns.Add("N9", typeof(string));
        _dtcaptura.Columns.Add("TrasladoMismoReg", typeof(string));
        _dtcaptura.Columns.Add("TrasladoDifeReg", typeof(string));
        _dtcaptura.Columns.Add("EpsAnterior", typeof(string));
        _dtcaptura.Columns.Add("CodigoEpsAnterior", typeof(string));

        //Declaracion juramentada
        _dtcaptura.Columns.Add("NombreConyuge", typeof(string));
        _dtcaptura.Columns.Add("TipoDocConyuge", typeof(string));
        _dtcaptura.Columns.Add("NoDocumentoConyuge", typeof(string));

        //Declaraciones y Autorizaciones
        _dtcaptura.Columns.Add("Aut69", typeof(string));
        _dtcaptura.Columns.Add("Aut70", typeof(string));
        _dtcaptura.Columns.Add("Aut71", typeof(string));
        _dtcaptura.Columns.Add("Aut72", typeof(string));
        _dtcaptura.Columns.Add("Aut73", typeof(string));
        _dtcaptura.Columns.Add("Aut74", typeof(string));
        _dtcaptura.Columns.Add("Aut75", typeof(string));
        _dtcaptura.Columns.Add("Aut76", typeof(string));
        _dtcaptura.Columns.Add("Aut77", typeof(string));
        _dtcaptura.Columns.Add("Aut78", typeof(string));
        _dtcaptura.Columns.Add("FInicioConvivencia", typeof(string));
        _dtcaptura.Columns.Add("DiaTextoFConvivencia", typeof(string));
        _dtcaptura.Columns.Add("AnoTextoFConvivencia", typeof(string));
        //Independiente
        _dtcaptura.Columns.Add("ActividadEcono", typeof(string));
        _dtcaptura.Columns.Add("ViviendaPropia", typeof(string));
        _dtcaptura.Columns.Add("PAgropecuario", typeof(string));
        _dtcaptura.Columns.Add("NEscolaridad", typeof(string));
        _dtcaptura.Columns.Add("PosicionOcupacional", typeof(string));
        _dtcaptura.Columns.Add("FInicioContrato", typeof(string));
        _dtcaptura.Columns.Add("AplicaUPC", typeof(string));
        _dtcaptura.Columns.Add("ValorUpc", typeof(string));
        _dtcaptura.Columns.Add("FechaNovedad", typeof(string));
        _dtcaptura.Columns.Add("CausaExcepcion", typeof(string));
        _dtcaptura.Columns.Add("CategoriaUpc", typeof(string));
        _dtcaptura.Columns.Add("ObservacionInternoMed", typeof(string));
        _dtcaptura.Columns.Add("VObservacionInternoMed", typeof(string)); //Valor
        return _dtcaptura;
    }

    /// <summary>

    /// Estructura beneficiarios.

    /// </summary>

    /// <returns>Resultado de la operación.</returns>

    public DataTable EstructuraBeneficiarios()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("BeneficiarioId", typeof(string));
        dt.Columns.Add("BeneficiarioTipoId", typeof(string));
        dt.Columns.Add("NombreBeneficiarioTipoId", typeof(string));
        dt.Columns.Add("Nombre1", typeof(string));
        dt.Columns.Add("Nombre2", typeof(string));
        dt.Columns.Add("Apellido1", typeof(string));
        dt.Columns.Add("Apellido2", typeof(string));
        dt.Columns.Add("NombreCompleto", typeof(string));
        dt.Columns.Add("ApellidoCompleto", typeof(string));
        dt.Columns.Add("IdParentesco", typeof(string));
        dt.Columns.Add("Parentesco", typeof(string));
        dt.Columns.Add("FechaNacimiento", typeof(string));
        dt.Columns.Add("DptoLugar", typeof(string));
        dt.Columns.Add("DepartamentoLugar", typeof(string));    //Nombre
        dt.Columns.Add("CiudadLugar", typeof(string));
        dt.Columns.Add("MunicipioLugar", typeof(string));       //Nombre

        dt.Columns.Add("IdGenero", typeof(string));
        dt.Columns.Add("IdGeneroIdent", typeof(string));
        dt.Columns.Add("SexoOtro", typeof(string));
        dt.Columns.Add("IdNacionalidad", typeof(string));
        dt.Columns.Add("Nacionalidad", typeof(string));         //Nombre
        dt.Columns.Add("IdPais", typeof(string));
        dt.Columns.Add("Pais", typeof(string));                 //Nombre
        dt.Columns.Add("Dpto", typeof(string));                 //Este es de contacto
        dt.Columns.Add("DepartamentoContacto", typeof(string)); //Nombre
        dt.Columns.Add("Ciudad", typeof(string));               //Este es de contacto
        dt.Columns.Add("MunicipioContacto", typeof(string));    //Nombre

        dt.Columns.Add("IdEtnia", typeof(string));
        dt.Columns.Add("ComunidadIndigena", typeof(string));
        dt.Columns.Add("Discapacidad", typeof(string));
        dt.Columns.Add("Categoria", typeof(string));
        dt.Columns.Add("Telefono", typeof(string));
        dt.Columns.Add("Celular", typeof(string));
        dt.Columns.Add("Correo", typeof(string));

        dt.Columns.Add("TieneEncuestaSisben", typeof(string));
        dt.Columns.Add(/*"IdSisben"*/"ClasificacionSisben", typeof(string));
        dt.Columns.Add("NivelClasificacionSisben", typeof(string));  //Nivel
        dt.Columns.Add("GrupoClasificacionSisben", typeof(string));  //Grupo

        dt.Columns.Add("IdPoblacionE", typeof(string));
        dt.Columns.Add("CodigoPoblacionE", typeof(string));
        dt.Columns.Add("Direccion", typeof(string));
        //dt.Columns.Add("Dpto", typeof(string));
        //dt.Columns.Add("Ciudad", typeof(string));
        dt.Columns.Add("IdZona", typeof(string));
        dt.Columns.Add("LocalidadComuna", typeof(string));
        dt.Columns.Add("IdIps", typeof(string));
        dt.Columns.Add("CodigoIps", typeof(string));
        dt.Columns.Add("RutaArchivos", typeof(string));
        dt.Columns.Add("ReplicarDC", typeof(string));//Replicar datos de contacto
        dt.Columns.Add("RutaArchivosBD", typeof(string));
        dt.Columns.Add("FInicioConvivencia", typeof(string));

        dt.Columns.Add("AplicaUPC", typeof(string));
        dt.Columns.Add("ValorUpc", typeof(string));
        dt.Columns.Add("CategoriaUpc", typeof(string));
        return dt;
    }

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
                _dsdatos = cDatos.SetRespuesta;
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

    //CONSULTAR TIPOS DE DOCUMENTOS Afiliacion electronica
    /// <summary>
    /// Consulta tipos documentos ae.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaTiposDocumentosAE()
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneral("dbo.paConsultaTipoDocumentoAE"))
            {
                _dsdatos = cDatos.SetRespuesta;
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
    /// Consulta parentesco x tipo documento fn.
    /// </summary>
    /// <param name="IdTipodocumento">Parámetro IdTipodocumento.</param>
    /// <param name="FechaNacimiento">Parámetro FechaNacimiento.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaParentescoXTipoDocumentoFN(string IdTipodocumento,string FechaNacimiento)
    {
        try
        {
            sParametros = IdTipodocumento + "," + FechaNacimiento;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paConsultaParentescoXTipoDocumentoFN"))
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
    /// Consulta documentos x parentesco.
    /// </summary>
    /// <param name="IdTipodocumento">Parámetro IdTipodocumento.</param>
    /// <param name="IdParentesco">Parámetro IdParentesco.</param>
    /// <param name="FechaNacimiento">Parámetro FechaNacimiento.</param>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaDocumentosXParentesco(string IdTipodocumento,string IdParentesco, 
                string FechaNacimiento, string IdRegimen)
    {
        try
        {
            sParametros = IdTipodocumento + "," + IdParentesco + "," + FechaNacimiento + "," + IdRegimen;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paConsultaDocumentosXParentesco"))
            {
                _dsdatos = cDatos.SetRespuesta;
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
    /// Actualizar solicitud afe.
    /// </summary>
    /// <param name="Opc">Parámetro Opc.</param>
    /// <param name="IdEstadoSolicitud">Parámetro IdEstadoSolicitud.</param>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <param name="RutaFormulario">Parámetro RutaFormulario.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ActualizarSolicitudAFE(Int16 Opc, string IdEstadoSolicitud,
                Int64 IdProduccion, string RutaFormulario)
    {
        try
        {
            sParametros = Opc + "," + IdEstadoSolicitud + "," + IdProduccion + "," + RutaFormulario;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paActualizarSolicitudAFE"))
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

    //
    /// <summary>
    /// Consulta produccion afe.
    /// </summary>
    /// <param name="FechaIni">Parámetro FechaIni.</param>
    /// <param name="FechaFin">Parámetro FechaFin.</param>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <param name="IdEstadoSolicitud">Parámetro IdEstadoSolicitud.</param>
    /// <param name="BeneficiarioTipoId">Parámetro BeneficiarioTipoId.</param>
    /// <param name="SearchText">Parámetro SearchText.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaProduccionAFE(string FechaIni, string FechaFin, int IdAsesor, 
            Int16 IdEstadoSolicitud, Int16 BeneficiarioTipoId, string SearchText)
    {
        try
        {
            sParametros = FechaIni + "," + FechaFin + "," + IdAsesor + "," + IdEstadoSolicitud
                    + "," + BeneficiarioTipoId + "," + SearchText;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paConsultaProduccionAFE"))
            {
                _dsdatos = cDatos.SetRespuesta;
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
    /// Conteo tablero afe.
    /// </summary>
    /// <param name="FechaIni">Parámetro FechaIni.</param>
    /// <param name="FechaFin">Parámetro FechaFin.</param>
    /// <param name="IdAsesor">Parámetro IdAsesor.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConteoTableroAFE(string FechaIni,string FechaFin, int IdAsesor)
    {
        try
        {
            sParametros = FechaIni + "," + FechaFin + "," + IdAsesor;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paConteoTableroAFE"))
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
    /// Consulta grupo familiar afe.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaGrupoFamiliarAFE(string IdProduccion)
    {
        try
        {
            sParametros = IdProduccion;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paConsultaGrupoFamiliarAFE"))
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

    //CONSULTAR EPS X REGIMEN
    /// <summary>
    /// Consulta eps x regimen.
    /// </summary>
    /// <param name="IdRegimen">Parámetro IdRegimen.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ConsultaEpsXRegimen(Int16 IdRegimen)
    {
        try
        {
            sParametros = IdRegimen.ToString();
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros,"dbo.paConsultaEpsXRegimen"))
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

    //VALIDA LA FECHA DE LA NOVEDAD
    /// <summary>
    /// Valida fecha novedad.
    /// </summary>
    /// <param name="FechaNovedad">Parámetro FechaNovedad.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidaFechaNovedad(string FechaNovedad)
    {
        try
        {
            sParametros = FechaNovedad;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaFechaNovedad"))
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
    /// Extrae una única columna de todas las filas como lista de strings.
    /// </summary>
    public List<string> DataTableColumnToStringList(DataTable table, string columnName)
    {
        if (table == null)
            throw new ArgumentNullException("table");
        if (!table.Columns.Contains(columnName))
            throw new ArgumentException("La columna especificada no existe: " + columnName, "columnName");

        List<string> result = new List<string>(table.Rows.Count);

        foreach (DataRow row in table.Rows)
        {
            object field = row[columnName];
            if (field != null && field != DBNull.Value)
                result.Add(field.ToString());
            else
                result.Add(String.Empty);
        }

        return result;
    }

    /// <summary>

    /// Valida datos basicos cotizante afe.

    /// </summary>

    /// <param name="IdTipodocumento">Parámetro IdTipodocumento.</param>

    /// <param name="NoDocumento">Parámetro NoDocumento.</param>

    /// <param name="TipoCotizante">Parámetro TipoCotizante.</param>

    /// <param name="IdEmpleador">Parámetro IdEmpleador.</param>

    /// <param name="emailEmpleador">Parámetro emailEmpleador.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ValidaDatosBasicosCotizanteAFE(Int16 IdTipodocumento, string NoDocumento,
            Int16 TipoCotizante, int IdEmpleador, string emailEmpleador)
    {
        try
        {
            sParametros = IdTipodocumento + "," + NoDocumento + "," + TipoCotizante + "," +
                IdEmpleador + "," + emailEmpleador;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaDatosBasicosCotizanteAFE"))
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

    /*public bool ValidaExisteCotizanteAE(Int16 IdTipodocumento, string NoDocumento,
            Int16 TipoCotizante, Int16 IdRegimen, 
            Int16 IdTipodocumentoEmpleador, string NoDocumentoEmpledor)
    {
        try
        {
            sParametros = IdTipodocumento + "," + NoDocumento + "," + TipoCotizante + "," + 
                IdRegimen + "," + IdTipodocumentoEmpleador + "," + NoDocumentoEmpledor;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaGFAE"))
            {
                _dsdatos = cDatos.SetRespuesta;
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
    }*/

    /// <summary>

    /// Valida tipo afiliacion afe.

    /// </summary>

    /// <param name="IdTipodocumento">Parámetro IdTipodocumento.</param>

    /// <param name="NoDocumento">Parámetro NoDocumento.</param>

    /// <param name="IdRegimen">Parámetro IdRegimen.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ValidaTipoAfiliacionAFE(Int16 IdTipodocumento, 
            string NoDocumento,Int16 IdRegimen)
    {
        try
        {
            sParametros = IdTipodocumento + "," + NoDocumento + "," + IdRegimen;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaTipoAfiliacionAFE"))
            {
                _dsdatos = cDatos.SetRespuesta;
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

    /// Valida afiliacion beneficiario afe.

    /// </summary>

    /// <param name="IdTipodocumento">Parámetro IdTipodocumento.</param>

    /// <param name="NoDocumento">Parámetro NoDocumento.</param>

    /// <param name="IdRegimen">Parámetro IdRegimen.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ValidaAfiliacionBeneficiarioAFE(Int16 IdTipodocumento,
            string NoDocumento, Int16 IdRegimen)
    {
        try
        {
            sParametros = IdTipodocumento + "," + NoDocumento + "," + IdRegimen;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaAfiliacionBeneficiarioAFE"))
            {
                _dsdatos = cDatos.SetRespuesta;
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

    /// Consulta declaracion autorizacion.

    /// </summary>

    /// <param name="IdProyecto">Parámetro IdProyecto.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool ConsultaDeclaracionAutorizacion(string IdProyecto)
    {
        try
        {           
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdProyecto, "dbo.paConsultaDeclaracionAutorizacion"))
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

    /// Actualizar id produccion.

    /// </summary>

    /// <param name="dtAE">Parámetro dtAE.</param>

    /// <param name="IdProduccion">Parámetro IdProduccion.</param>

    /// <returns>Resultado de la operación.</returns>

    public DataTable ActualizarIdProduccion(DataTable dtAE, string IdProduccion)
    {
        if (dtAE != null)
        {
            foreach (DataRow rRow in dtAE.Rows)
            {
                rRow["IdProduccion"] = IdProduccion;
            }
        }
        return dtAE;
    }

    /// <summary>

    /// Insertar log ocr.

    /// </summary>

    /// <param name="FileName">Parámetro FileName.</param>

    /// <param name="TipoMotorOCR">Parámetro TipoMotorOCR.</param>

    /// <param name="txtFind">Parámetro txtFind.</param>

    /// <param name="Coincidencia">Parámetro Coincidencia.</param>

    /// <param name="IdAsesor">Parámetro IdAsesor.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool InsertarLogOCR(string FileName, Int16 TipoMotorOCR,
            string txtFind,string Coincidencia,int IdAsesor)
    {
        try
        {
            sParametros = FileName + "," + TipoMotorOCR + "," + txtFind + "," + 
                    Coincidencia + "," + IdAsesor;
            if (cDatos.EjecutarProcedimientoGeneralNoQuery(sParametros, "dbo.paInsertarLogOCR"))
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

    /// Historico update correo empleador.

    /// </summary>

    /// <param name="IdAsesor">Parámetro IdAsesor.</param>

    /// <param name="NoIdentificacion">Parámetro NoIdentificacion.</param>

    /// <param name="CorreoEmpresa">Parámetro CorreoEmpresa.</param>

    /// <returns>Resultado de la operación.</returns>

    public bool HistoricoUpdateCorreoEmpleador(string IdAsesor, string NoIdentificacion,
            string CorreoEmpresa)
    {
        try
        {
            sParametros = IdAsesor + "," + NoIdentificacion + "," + CorreoEmpresa;
            if (cDatos.EjecutarProcedimientoGeneralNoQuery(sParametros, "dbo.phUpdateCorreoEmpleador"))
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


    //public bool Live()
    //{
    //    try
    //    {
    //        if (cDatos.EjecutarProcedimientoGeneral("dbo.paDashboard_GetNuevos"))
    //        {
    //            _dtDatos = cDatos.SetRespuesta.Tables[0];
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

    /// <summary>

    /// Leer campos desde json.

    /// </summary>

    /// <param name="rutaArchivo">Parámetro rutaArchivo.</param>

    /// <returns>Resultado de la operación.</returns>

    public List<PdfCamposFAE> LeerCamposDesdeJson(string rutaArchivo)
    {
        string json = File.ReadAllText(rutaArchivo);
        return JsonConvert.DeserializeObject<List<PdfCamposFAE>>(json);
    }    

    public class PdfCamposPorSeccion
    {
        public List<PdfCamposFAE> Cotizante { get; set; }
        public List<PdfCamposFAE> Conyuge { get; set; }
        public List<PdfCamposFAE> Beneficiario_DatosBasicos { get; set; }
        public List<PdfCamposFAE> Beneficiario_DatosComplementarios { get; set; }
        public List<PdfCamposFAE> Beneficiario_DatosFinales { get; set; }
        public List<PdfCamposFAE> CartaDD { get; set; }
        //public List<PdfCamposFAE> Beneficiario { get; set; }
    }

    public class PdfCamposFAE
    {
        public string Seccion { get; set; }
        public string NombreCampo { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public string Valor { get; set; } // Solo para las marcas tipo opción
        public double IncrementoY { get; set; } // Opcional para eje Y
        public List<double> OffsetsY { get; set; } // nuevo, para incrementos individuales por fila
    }
}


public class DatosCotizante
{
    public string BeneficiarioTipoId { get; set; }
    public string BeneficiarioId { get; set; }
    public string RutaArchivos { get; set; }
    public string NoRadicadoTmp { get; set; }
    public string IdProduccion { get; set; }
    public string TipoAfiliacionBD { get; set; }    
}

public class DatosEmpleador
{
    public int Id { set; get; }
    public string Correo { get; set; }
    public string Direccion { get; set; }
    public string Telefono { get; set; }
    public string DptoEmpresa { get; set; }
    public string CiudadEmpresa { get; set; }
    public string NombreDptoEmp { get; set; }
    public string NombreCiudadEmp { get; set; }
}

/*"DptoEmpresa", typeof(string));
        _dtcaptura.Columns.Add("CiudadEmpresa"*/
#endregion
