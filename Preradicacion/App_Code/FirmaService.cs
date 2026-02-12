using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Mail;
using System.Data;


#region FirmaService
/// <summary>
/// Descripción breve de FirmaService
/// </summary>
public class FirmaService
{
    private dalGeneral.Dal cDatos = new dalGeneral.Dal("CnBD");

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
    public FirmaService()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    //Valida documentos firmados
    /// <summary>
    /// Valida documentos firmados.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidaDocumentosFirmados(string IdProduccion)
    {        
        try
        {            
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdProduccion, "dbo.paValidaDocumentosFirmadosAFE"))
            {
                return Convert.ToBoolean(cDatos.SetRespuesta.Tables[0].Rows[0]["TodosFirmados"].ToString());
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

    //Generar No. de formulario
    /// <summary>
    /// Generar no formulario afe.
    /// </summary>
    /// <param name="Token">Parámetro Token.</param>
    /// <param name="sFileUrl">Parámetro sFileUrl.</param>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool GenerarNoFormularioAFE(string Token,string sFileUrl,string IdProduccion)
    {
        try
        {
            string sParametros = Token + "," + sFileUrl + "," + IdProduccion;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paCalcularNoFormularioAFE"))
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

    //Actualizar token
    /// <summary>
    /// Actualizar token.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ActualizarToken(string IdProduccion)
    {
        try
        {
            if (cDatos.EjecutarProcedimientoGeneralParametros(IdProduccion, "dbo.paActualizarTokenAFE"))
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

    //Solicitud Firma Por IdProduccion
    /// <summary>
    /// Generar token afiliacion digital.
    /// </summary>
    /// <param name="Proyecto">Parámetro Proyecto.</param>
    /// <param name="Slot">Parámetro Slot.</param>
    /// <param name="RutaFileName">Parámetro RutaFileName.</param>
    /// <param name="sNameFilePdf">Parámetro sNameFilePdf.</param>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool GenerarTokenAfiliacionDigital(string Proyecto, string Slot,
            string RutaFileName, string sNameFilePdf, Int64 IdProduccion)
    {

        string sParametros;
        try
        {
            string token = Guid.NewGuid().ToString();
            sParametros = Proyecto + "," + Slot + "," + RutaFileName + "," +
                sNameFilePdf + "," + IdProduccion;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paGenerarTokenAfiliacionDigital"))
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

    //Valida si la firma fue efectiva
    /// <summary>
    /// Valida firma afe.
    /// </summary>
    /// <param name="IdProduccion">Parámetro IdProduccion.</param>
    /// <param name="Slot">Parámetro Slot.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidaFirmaAFE(string IdProduccion, string Slot)
    {
        string sParametros;
        try
        {
            sParametros = IdProduccion + "," + Slot;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidaFirmaAFE"))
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

    //Solicitud Firma (Borrar)
    /// <summary>
    /// Solicitud firma.
    /// </summary>
    /// <param name="RadicadoTmp">Parámetro RadicadoTmp.</param>
    /// <param name="Slot">Parámetro Slot.</param>
    /// <param name="RutaFileName">Parámetro RutaFileName.</param>
    /// <param name="NombreAquien">Parámetro NombreAquien.</param>
    /// <param name="sNameFilePdf">Parámetro sNameFilePdf.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool SolicitudFirma(string RadicadoTmp, string Slot, 
            string RutaFileName, string NombreAquien,string sNameFilePdf)
    {

        string sParametros;
        try
        {
            string token = Guid.NewGuid().ToString();
            sParametros = token + "," + RadicadoTmp + "," + Slot + "," + RutaFileName + "," + 
                sNameFilePdf + "," + NombreAquien;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paSolicitudFirma"))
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

    //Solicitud Firma
    /// <summary>
    /// Datos correo.
    /// </summary>
    /// <param name="NombreAquien">Parámetro NombreAquien.</param>
    /// <param name="sBaseUrl">Parámetro sBaseUrl.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool DatosCorreo(string NombreAquien, string sBaseUrl)
    {

        string sParametros;
        try
        {
            sParametros = NombreAquien + "," + sBaseUrl;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paDatosCorreo"))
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

    //Valida Token
    /// <summary>
    /// Validar token.
    /// </summary>
    /// <param name="Token">Parámetro Token.</param>
    /// <param name="Slot">Parámetro Slot.</param>
    /// <returns>Resultado de la operación.</returns>
    public bool ValidarToken(string Token, string Slot)
    {
        string sParametros;
        try
        {
            sParametros = Token + "," + Slot;
            if (cDatos.EjecutarProcedimientoGeneralParametros(sParametros, "dbo.paValidarTokenAFE"))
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

    // Llamar este método cuando quieras pedir firmas
    /// <summary>
    /// Crear solicitud y enviar.
    /// </summary>
    /// <param name="pdfFileName">Parámetro pdfFileName.</param>
    /// <param name="emailAfiliado">Parámetro emailAfiliado.</param>
    /// <param name="emailEmpleador">Parámetro emailEmpleador.</param>
    public void CrearSolicitudYEnviar(string pdfFileName, string emailAfiliado, string emailEmpleador)
    {
        // 1. Generar token único
        string token = Guid.NewGuid().ToString();

        // 2. Crear registro en BD (aquí simulado)
        SolicitudFirma sol = new SolicitudFirma
        {
            Token = token,
            PdfFileName = pdfFileName,
            FirmadoAfiliado = false,
            FirmadoEmpleador = false,
            FechaExpiracion = DateTime.Now.AddHours(24)
        };
        GuardarSolicitudEnBaseDeDatos(sol);

        // 3. Construir enlaces
        string baseUrl = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority)
                         + VirtualPathUtility.ToAbsolute("~/Firmar.aspx");

        string linkAfiliado = baseUrl + "?token=" + token + "&slot=1";
        string linkEmpleador = baseUrl + "?token=" + token + "&slot=2";

        // 4. Enviar emails
        EnviarEmail(emailAfiliado, "Por favor firme como afiliado", linkAfiliado);
        EnviarEmail(emailEmpleador, "Por favor firme como empleador", linkEmpleador);
    }

    /// <summary>

    /// Enviar email.

    /// </summary>

    /// <param name="to">Parámetro to.</param>

    /// <param name="subject">Parámetro subject.</param>

    /// <param name="link">Parámetro link.</param>

    private void EnviarEmail(string to, string subject, string link)
    {
        MailMessage mail = new MailMessage();
        mail.To.Add(to);
        mail.Subject = subject;
        mail.Body = "Haga clic en el siguiente enlace para firmar:\n\n" + link;
        mail.IsBodyHtml = false;

        SmtpClient smtp = new SmtpClient("smtp.tu-servidor.com");
        smtp.Credentials = new System.Net.NetworkCredential("no.respondersatneps@gmail.com", "pqva bzyl lxew exek");
        smtp.Send(mail);
    }

    // Stubs de BD — reemplaza con acceso real
    /// <summary>
    /// Guardar solicitud en base de datos.
    /// </summary>
    /// <param name="sol">Parámetro sol.</param>
    private void GuardarSolicitudEnBaseDeDatos(SolicitudFirma sol) { /* INSERT */ }
    
    /// <summary>
    
    /// Obtener solicitud de firma.
    
    /// </summary>
    
    /// <param name="token">Parámetro token.</param>
    
    /// <returns>Resultado de la operación.</returns>
    
    public SolicitudFirma ObtenerSolicitudDeFirma(string token)
    {
        // SELECT * FROM SolicitudFirma WHERE Token = token
        // Simulo:
        return new SolicitudFirma
        {
            Token = token,
            PdfFileName = "miDocumento.pdf",
            FirmadoAfiliado = false,
            FirmadoEmpleador = false,
            FechaExpiracion = DateTime.Now.AddHours(24)
        };
    }
    /// <summary>
    /// Actualizar solicitud en base de datos.
    /// </summary>
    /// <param name="sol">Parámetro sol.</param>
    public void ActualizarSolicitudEnBaseDeDatos(SolicitudFirma sol) { /* UPDATE */ }
}

// Modelo de datos
public class SolicitudFirma
{
    public string Token { get; set; }
    public string PdfFileName { get; set; }
    public bool FirmadoAfiliado { get; set; }
    public bool FirmadoEmpleador { get; set; }
    public DateTime FechaExpiracion { get; set; }
}
#endregion
