using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class controls_AFE_ctrfirma : System.Web.UI.UserControl
{
    csUsuario cUsuario = new csUsuario();

    protected void Page_Load(object sender, EventArgs e)
    {
        cUsuario = (csUsuario)Session["Usuario"];
        if (!IsPostBack)
        {
            string a = string.Empty;
            // URLs de firma con token
            //txtUrlCotizante.Text = ObtenerUrlFirma("1");
            //txtUrlEmpleador.Text = ObtenerUrlFirma("2");
            //txtUrlEnte.Text = ObtenerUrlFirma("3");

            // Mostrar u ocultar tarjetas
            //divEmpleador.Visible = ValidarEmpleadorDebeFirmar();
            //divEnte.Visible = ValidarEnteDebeFirmar();

            // === ESTADO INICIAL DESDE "BD" (por ahora Session)
            // si no vienen en Session pon "PENDIENTE"
           
            /*
                var s = HttpContext.Current.Session;
                string cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
                string emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
                string ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();
            */

            // === SI VUELVE POR REDIRECT DESDE FirmaAFE.aspx (flujo correo)
            //string done = Request.QueryString["done"];
            //string slot = Request.QueryString["slot"]; // "1","2","3"

            //if (!string.IsNullOrEmpty(done) && done == "1" && !string.IsNullOrEmpty(slot))
            //{
            //    // forzamos firma en session
            //    GrabarFirmaEnServidor(slot);
            //    // refrescamos variables locales
            //    cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
            //    emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
            //    ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();
            //}

            //// Pintar cada tarjeta según estado
            //PintarEstadoUI("cotizante", cot);
            //PintarEstadoUI("empleador", emp);
            //PintarEstadoUI("ente", ent);

            //// Refrescar estado global
            //ActualizarEstadoGeneral();
            
            /*CargarYRepintarEstados();*/
        }
    }

    public void GenerarUrlTarjetas(DataRow Cotizante)
    {
        lblNumeroFormulario.Text = "AF-"+ Cotizante["RadicadoTmp"].ToString();
        lblFechaRadicacion.Text = DateTime.Now.ToString("dd/MM/yyyy");
        lblEstadoGeneral.Text = "Pendiente de firmas";

        var s = HttpContext.Current.Session;
        string cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
        string emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
        string ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();

        // Pintar cada tarjeta según estado
        PintarEstadoUI("cotizante", cot);
        PintarEstadoUI("empleador", emp);
        PintarEstadoUI("ente", ent);

        //Cotizante
        // URLs de firma con token
        if (Cotizante != null)
        {
            txtUrlCotizante.Text = ObtenerUrlFirma("1", 
                Convert.ToInt64(Cotizante["IdProduccion"].ToString()),"1",
                Session["RutaRelativaBD"].ToString(),
                Session["NombreFormularioAfiliacion"].ToString());

            Session["IdProducccionAFE"] = Cotizante["IdProduccion"].ToString();

            //Mostrar Tarjeta del Empleador
            if (ValidarEmpleadorDebeFirmar(Cotizante))
            {
                divEmpleador.Visible = true;

                txtUrlEmpleador.Text = ObtenerUrlFirma("1",
                    Convert.ToInt64(Cotizante["IdProduccion"].ToString()), "2",
                    Session["RutaRelativaBD"].ToString(),
                    Session["NombreFormularioAfiliacion"].ToString());
                
            }
            else
                divEmpleador.Visible = false;

            //Implementar Ente
            divEnte.Visible = ValidarEnteDebeFirmar();
            hfUrlEnte.Value = string.Empty; ;

        }
            
    }

    private void CargarYRepintarEstados()
    {
        FirmaService cFirma = new FirmaService();

        if (Session["IdProducccionAFE"] != null)
        {
            if (cFirma.ValidaFirmaAFE(Session["IdProducccionAFE"].ToString(), "1"))
            {
                if (cFirma.DtDatos.Rows[0]["Mensaje"].ToString() == "FIRMADO")
                    Session["Firma_cotizante"] = cFirma.DtDatos.Rows[0]["Mensaje"].ToString();
            }

            if (cFirma.ValidaFirmaAFE(Session["IdProducccionAFE"].ToString(), "2"))
            {
                if (cFirma.DtDatos.Rows[0]["Mensaje"].ToString() == "FIRMADO")
                    Session["Firma_empleador"] = cFirma.DtDatos.Rows[0]["Mensaje"].ToString();
            }

            if (cFirma.ValidaFirmaAFE(Session["IdProducccionAFE"].ToString(), "3"))
            {
                if (cFirma.DtDatos.Rows[0]["Mensaje"].ToString() == "FIRMADO")
                    Session["Firma_ente"] = cFirma.DtDatos.Rows[0]["Mensaje"].ToString();
            }
        }
        

        var s = HttpContext.Current.Session;
        string cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
        string emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
        string ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();

        PintarEstadoUI("cotizante", cot);
        PintarEstadoUI("empleador", emp);
        PintarEstadoUI("ente", ent);

        ActualizarEstadoGeneral();
    }

    // ================== METODO UTIL INTERNO ==================
    private void PintarEstadoUI(string tipo, string estadoSession)
    {
        // estadoSession = "PENDIENTE" o "FIRMADO" o "CORREO"
        string texto;
        string css;

        if (estadoSession == "FIRMADO")
        {
            texto = "Firma realizada";
            css = "badge bg-success badge-estado";
        }
        else if (estadoSession == "CORREO")
        {
            texto = "Enlace enviado";
            css = "badge bg-secondary badge-estado";
        }
        else
        {
            texto = "Pendiente de firma";
            css = "badge bg-danger badge-estado";
        }

        if (cUsuario.Regimen == "2")
            lblUsuario.Text = "Cotizante";
        else
            lblUsuario.Text = "Afiliado cabeza de familia";
        switch (tipo)
        {
            case "cotizante":
                lblEstadoCotizante.Text = texto;
                lblEstadoCotizante.CssClass = css;
                btnFirmaCotizanteLocal.Enabled = (estadoSession != "FIRMADO");
                btnFirmaCotizanteCorreo.Enabled = (estadoSession != "FIRMADO");
                break;

            case "empleador":
                lblEstadoEmpleador.Text = texto;
                lblEstadoEmpleador.CssClass = css;
                btnFirmaEmpleadorLocal.Enabled = false;// (estadoSession != "FIRMADO");
                btnFirmaEmpleadorCorreo.Enabled = estadoSession != "FIRMADO";
                break;

            case "ente":
                lblEstadoEnte.Text = texto;
                lblEstadoEnte.CssClass = css;
                btnFirmaEnteLocal.Enabled = false;//(estadoSession != "FIRMADO");
                btnFirmaEnteCorreo.Enabled = estadoSession != "FIRMADO";
                break;
        }
    }

    // ================== ACTUALIZA ESTADO GLOBAL ==================
    private void ActualizarEstadoGeneral()
    {
        bool cotFirmado = lblEstadoCotizante.Text == "Firma realizada";
        bool empFirmado = lblEstadoEmpleador.Text == "Firma realizada" || !divEmpleador.Visible;
        bool entFirmado = lblEstadoEnte.Text == "Firma realizada" || !divEnte.Visible;

        if (cotFirmado && empFirmado && entFirmado)
        {
            lblEstadoGeneral.Text = "Firmas completadas";
            lblEstadoGeneral.CssClass = "badge bg-success px-3 py-2 fs-6";


        }
        else if (cotFirmado || empFirmado || entFirmado)
        {
            if (cotFirmado && !divEnte.Visible)
            {
                lblEstadoGeneral.Text = "Firmas en proceso";
                lblEstadoGeneral.CssClass = "badge bg-info text-white px-3 py-2 fs-6";
            }
            else if (cotFirmado && !divEmpleador.Visible)
            {
                lblEstadoGeneral.Text = "Firmas en proceso";
                lblEstadoGeneral.CssClass = "badge bg-info text-white px-3 py-2 fs-6";
            }
            else
            {
                lblEstadoGeneral.Text = "Pendiente de firmas";
                lblEstadoGeneral.CssClass = "badge bg-warning text-dark px-3 py-2 fs-6";
            }

        }
        else
        {
            lblEstadoGeneral.Text = "Pendiente de firmas";
            lblEstadoGeneral.CssClass = "badge bg-warning text-dark px-3 py-2 fs-6";

        }
    }

    // ================== WEBMETHODS PARA JS ==================

    // llamado desde el iframe vía postMessage -> fetch() en JS
    [WebMethod]
    public static string MarcarFirmanteComoFirmado(string slot)
    {
        // slot "1","2","3"
        GrabarFirmaEnServidor(slot);
        return "OK";
    }

    // llamado desde JS de OpcionesFirma.aspx para recargar banda general
    [WebMethod]
    public static string VerificarEstadoGeneral()
    {
        var s = HttpContext.Current.Session;
        string cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
        string emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
        string ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();

        if (cot == "FIRMADO" && emp == "FIRMADO" && ent == "FIRMADO")
            return "COMPLETADO";
        else if (cot == "FIRMADO" || emp == "FIRMADO" || ent == "FIRMADO")
            return "EN_PROCESO";
        else
            return "PENDIENTE";
    }


    // ================== HELPERS SIMULANDO BD ==================
    private static void GrabarFirmaEnServidor(string slot)
    {

        // Aquí en real llamarías a tu capa de negocio:
        // FirmaNegocio.ConfirmarFirma(idFormulario, slot);
        
        // En demo: guardamos Session["Firma_xxx"]="FIRMADO"
        string tipo = SlotToTipo(slot);

        HttpContext.Current.Session["Firma_" + tipo] = "FIRMADO";
    }

    private string ObtenerUrlFirma(string Proyecto, Int64 IdProduccion,string slot, 
            string RutaArchivoPdf, string sNameFilePdf)
    {
        FirmaService cFirma = new FirmaService();

        if (cFirma.GenerarTokenAfiliacionDigital(Proyecto, slot, RutaArchivoPdf,
                sNameFilePdf, IdProduccion))
        {
            if (cFirma.DtDatos.Rows.Count>0)
            {
                return cFirma.DtDatos.Rows[0]["Url"].ToString();
            }
        }       
        return "";
    }

    private bool ValidarEmpleadorDebeFirmar(DataRow Cotizante)
    {
        if (cUsuario.Regimen =="1")//Subsidiado
        {
            return false;
        }

        //Si es inclusiones no se debe pedir la tarjeta empleador
        if (Cotizante["TipoAfiliacionBD"].ToString() == "2")
        {
            return false;
        }

        if (cUsuario.Regimen == "2")//Contributivo
        {
            //Inicio relacion laboral (reingreso) y es independiente o pensionado
            if (Cotizante["TipoAfiliacionBD"].ToString() == "3" &&
                 (Cotizante["TipoCotizante"].ToString() == "1" || Cotizante["TipoCotizante"].ToString() == "2")) 
            {
                return false;
            }
            //Afiliacion y tipo cotizante pensionado
            else if (Cotizante["TipoAfiliacionBD"].ToString() == "1" &&
                 Cotizante["TipoCotizante"].ToString() == "2")
            {
                return false;
            }
        }
        
        if (Cotizante != null)
        {
            //Si es Independiente no lo muestre
            if (Cotizante["TipoCotizante"].ToString() == "1")
            {
                //Session["Firma_empleador"] = "FIRMADO";
                return false;
            }
        }
        return true;
    }
    private bool ValidarEnteDebeFirmar()
    {
        Session["Firma_ente"] = "FIRMADO";
        return false;
    }

    protected void btnFirmaCotizanteCorreo_Click(object sender, EventArgs e)
    {
        FirmaService cFirma = new FirmaService();
        csEmail email = new csEmail();
        string Aquien = string.Empty;

        lstErrors.Text = string.Empty;
        if (Session["DatosCapturaAE"]!= null)
        {
            DataRow Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
            Aquien = Cotizante["Nombre1"].ToString() + " " + Cotizante["Nombre2"].ToString() + " " +
                    Cotizante["Apellido1"].ToString() + " " + Cotizante["Apellido2"].ToString();

            if (cFirma.DatosCorreo(Aquien, txtUrlCotizante.Text.Trim()))
            {
                //Enviar Email Cotizante
                if (email.SendMail(cFirma.DtDatos.Rows[0]["EmailBD"].ToString(),
                        Cotizante["Correo"].ToString(),
                    cFirma.DtDatos.Rows[0]["Asunto"].ToString(),
                    cFirma.DtDatos.Rows[0]["Body"].ToString(),
                    string.Empty, null, cFirma.DtDatos.Rows[0]["Smtp"].ToString(),
                    cFirma.DtDatos.Rows[0]["Pass"].ToString(), 587, true))
                {
                    HttpContext.Current.Session["Firma_cotizante"] = "CORREO";                    
                }
                else
                {
                    lstErrors.Text = "<span class=\"text-danger text-bold\">Error enviando correo: " + email.Mensaje + "</span>";
                }
            }
            else
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Error consultando datos correo: " + cFirma.Mensaje + "</span>";
            }
            CargarYRepintarEstados();
        }   
    }

    protected void btnFirmaEmpleadorCorreo_Click(object sender, EventArgs e)
    {
        FirmaService cFirma = new FirmaService();
        csEmail email = new csEmail();
        string Aquien = string.Empty;

        lstErrors.Text = string.Empty;
        if (Session["DatosCapturaAE"] != null)
        {
            DataRow Cotizante = ((DataTable)Session["DatosCapturaAE"]).AsEnumerable().FirstOrDefault(r => r["TipoBeneficiario"].ToString() == "0");
            Aquien = Cotizante["RazonSocial"].ToString();

            if (cFirma.DatosCorreo(Aquien, txtUrlEmpleador.Text.Trim()))
            {
                //Enviar Email Empleador
                if (email.SendMail(cFirma.DtDatos.Rows[0]["EmailBD"].ToString(),
                        Cotizante["CorreoEmpresa"].ToString(),
                        cFirma.DtDatos.Rows[0]["Asunto"].ToString(),
                        cFirma.DtDatos.Rows[0]["Body"].ToString(),
                        string.Empty, null, cFirma.DtDatos.Rows[0]["Smtp"].ToString(),
                        cFirma.DtDatos.Rows[0]["Pass"].ToString(), 587, true))
                {
                    HttpContext.Current.Session["Firma_empleador"] = "CORREO";
                }
                else
                {
                    lstErrors.Text = "<span class=\"text-danger text-bold\">Error enviando correo: " + email.Mensaje + "</span>";
                }
            }
            else
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Error consultando datos correo: " + cFirma.Mensaje + "</span>";
            }
        }

        //PintarEstadoUI("empleador", "CORREO");
        //ActualizarEstadoGeneral();
        CargarYRepintarEstados();
    }
    protected void btnFirmaEnteCorreo_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Session["Firma_ente"] = "CORREO";
        //PintarEstadoUI("ente", "CORREO");
        //ActualizarEstadoGeneral();
        CargarYRepintarEstados();
    }

    // util
    private static string SlotToTipo(string slot)
    {
        switch (slot)
        {
            case "1": return "cotizante";
            case "2": return "empleador";
            case "3": return "ente";
            default: return "desconocido";
        }
    }

    protected void btnFin_Click(object sender, EventArgs e)
    {
       
        if ((Session["Firma_cotizante"] as string) == "PENDIENTE" || Session["Firma_cotizante"] == null)
        {
            lstErrors.Text = "<span class=\"text-danger text-bold\">Aun esta pendiente la firma del Cotizante, puede firmar en este momento o enviar solicitud por correo.</span>";
            CargarYRepintarEstados();
            return;
        }
        
        if (divEmpleador.Visible)
        {
            if ((Session["Firma_empleador"] as string) == "PENDIENTE" || Session["Firma_empleador"]==null)
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Aun esta pendiente la firma del empleador, envie la solicitud por correo.</span>";
                CargarYRepintarEstados();
                return;
            }
        }

        if(divEnte.Visible)
        {
            if ((Session["Firma_ente"] as string) == "PENDIENTE" || Session["Firma_ente"]==null)
            {
                lstErrors.Text = "<span class=\"text-danger text-bold\">Aun esta pendiente la firma del ente, envie la solicitud por correo.</span>";
                CargarYRepintarEstados();
                return;
            }
        }
        Response.Redirect("endfae.aspx");
    }
}