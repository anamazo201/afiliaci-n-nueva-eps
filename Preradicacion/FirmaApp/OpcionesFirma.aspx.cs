/*
 * Archivo: OpcionesFirma.aspx.cs
 * Proyecto: FirmaApp (WebForms) - Código comentado para auditoría
 * Propósito: Presentación y gestión de URLs/opciones para firmas (cotizante/empleador/ente).
 *
 * Notas de auditoría (resumen):
 * - Este archivo contiene lógica de servidor (code-behind) para una página WebForms.
 * - Se documentan validaciones de sesión, control de flujo (redirect), y acceso a recursos (archivos/config).
 * - No se modifica la lógica original; solo se agregan comentarios y documentación XML.
 *
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Presentación y gestión de URLs/opciones para firmas (cotizante/empleador/ente).
/// </summary>
public partial class FirmaApp_OpcionesFirma : System.Web.UI.Page
{
    
    #region Dependencias / Servicios
    // Servicios auxiliares usados por la página (BD, firmas, etc.).
    #endregion

protected void Page_Load(object sender, EventArgs e)
    {
        
        // Punto de entrada de la página: aquí se valida sesión, parámetros y se inicializa la vista.
if (!IsPostBack)
        {
            lblNumeroFormulario.Text = "AF-2025-000123";
            lblFechaRadicacion.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblEstadoGeneral.Text = "Pendiente de firmas";

            // URLs de firma con token
            txtUrlCotizante.Text = ObtenerUrlFirma("1");
            txtUrlEmpleador.Text = ObtenerUrlFirma("2");
            txtUrlEnte.Text = ObtenerUrlFirma("3");

            // Mostrar u ocultar tarjetas
            divEmpleador.Visible = ValidarEmpleadorDebeFirmar();
            divEnte.Visible = ValidarEnteDebeFirmar();

            // === ESTADO INICIAL DESDE "BD" (por ahora Session)
            // si no vienen en Session pon "PENDIENTE"
            var s = HttpContext.Current.Session;
            string cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
            string emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
            string ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();

            // === SI VUELVE POR REDIRECT DESDE FirmaAFE.aspx (flujo correo)
            string done = Request.QueryString["done"];
            string slot = Request.QueryString["slot"]; // "1","2","3"

            if (!string.IsNullOrEmpty(done) && done == "1" && !string.IsNullOrEmpty(slot))
            {
                // forzamos firma en session
                GrabarFirmaEnServidor(slot);
                // refrescamos variables locales
                cot = (s["Firma_cotizante"] ?? "PENDIENTE").ToString();
                emp = (s["Firma_empleador"] ?? "PENDIENTE").ToString();
                ent = (s["Firma_ente"] ?? "PENDIENTE").ToString();
            }

            //// Pintar cada tarjeta según estado
            //PintarEstadoUI("cotizante", cot);
            //PintarEstadoUI("empleador", emp);
            //PintarEstadoUI("ente", ent);

            //// Refrescar estado global
            //ActualizarEstadoGeneral();
            CargarYRepintarEstados();
        }
    }

    private void CargarYRepintarEstados()
    {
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
                btnFirmaEmpleadorLocal.Enabled = (estadoSession != "FIRMADO");
                btnFirmaEmpleadorCorreo.Enabled = (estadoSession != "FIRMADO");
                break;

            case "ente":
                lblEstadoEnte.Text = texto;
                lblEstadoEnte.CssClass = css;
                btnFirmaEnteLocal.Enabled = (estadoSession != "FIRMADO");
                btnFirmaEnteCorreo.Enabled = (estadoSession != "FIRMADO");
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

    private string ObtenerUrlFirma(string slot)
    {
        // aquí tú generas el token real
        if (slot == "1")
            return "http://localhost:1123/FirmaApp/inicio.aspx?token=4fbe8bd3-4956-484b-b0f3-fe3e444bf3eb&slot=1";
        if (slot == "2")
            return "http://localhost:1123/FirmaApp/inicio.aspx?token=2195fa4e-889f-4fd7-a1c8-a758de42e0d1&slot=2";
        if (slot == "3")
            return "http://localhost:1123/FirmaApp/inicio.aspx?token=xxxxxx-ente-xxxx&slot=3";
        return "";
    }
    
    private bool ValidarEmpleadorDebeFirmar() {
        //Session["Firma_empleador"] = "FIRMADO";
        return true; 
    }
    private bool ValidarEnteDebeFirmar() {
        Session["Firma_ente"] = "FIRMADO";
        return false; 
    }

    protected void btnFirmaCotizanteCorreo_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Session["Firma_cotizante"] = "CORREO";
        //PintarEstadoUI("cotizante", "CORREO");
        //ActualizarEstadoGeneral();
        CargarYRepintarEstados();
    }
    protected void btnFirmaEmpleadorCorreo_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Session["Firma_empleador"] = "CORREO";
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
}