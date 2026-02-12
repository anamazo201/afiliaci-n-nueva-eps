/*
 * Archivo: inicio.aspx.cs
 * Proyecto: FirmaApp (WebForms) - Código comentado para auditoría
 * Propósito: Página de inicio: valida token/slot y prepara variables de sesión para el flujo de firma.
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
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Página de inicio: valida token/slot y prepara variables de sesión para el flujo de firma.
/// </summary>
public partial class FirmaApp_inicio : System.Web.UI.Page
{
    
    #region Dependencias / Servicios
    // Servicios auxiliares usados por la página (BD, firmas, etc.).
    #endregion

FirmaService cFirmaService = new FirmaService();
   

    protected void Page_Load(object sender, EventArgs e)
    {
        
        // Punto de entrada de la página: aquí se valida sesión, parámetros y se inicializa la vista.
if (!IsPostBack)
        {
            Session["slot"] = null;
            Session["token"] = null;
            Session["RutaFileName"] = null;
            Session["FileNamePdf"] = null;
            //Session["RadicadoTmp"] = null;
            Session["IdProduccionFirma"] = null;
            Session["IdFirma"] = null;
            if (Request.QueryString["token"] != null &&
                    Request.QueryString["slot"] != null)
            {
                if (!cFirmaService.ValidarToken(Request.QueryString["token"].ToString(),
                    Request.QueryString["slot"].ToString()))
                {
                    // Mensaje a mostrar en Message.aspx (información para el usuario)
                Session["msg"] = cFirmaService.Mensaje;
                    // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("Message.aspx?status=invalid");
                }
                else
                {
                    Session["slot"] = Request.QueryString["slot"].ToString();
                    Session["token"] = Request.QueryString["token"].ToString();
                    Session["RutaFileName"] = cFirmaService.DtDatos.Rows[0]["RutaFileName"].ToString();
                    Session["FileNamePdf"] = cFirmaService.DtDatos.Rows[0]["FileNamePdf"].ToString();
                    //Session["RadicadoTmp"] = cFirmaService.DtDatos.Rows[0]["RadicadoTmp"].ToString();
                    Session["IdProduccionFirma"] = cFirmaService.DtDatos.Rows[0]["IdProduccion"].ToString();
                    Session["IdFirma"] = cFirmaService.DtDatos.Rows[0]["IdFirma"].ToString();
                }
            }
            else
            {
                // Mensaje a mostrar en Message.aspx (información para el usuario)
                Session["msg"] = "(INI) No se encuentran datos necesarios para realizar la firma.";
                // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("Message.aspx?status=invalid");
            }
        }
    }
    protected void btnContinuar_Click(object sender, EventArgs e)
    {
        //// Redirección controlada ante validación/flujo de negocio
                Response.Redirect("~/VerPdf.aspx?token=" + Request.QueryString["token"] + "&slot=" + Request.QueryString["slot"]);
        if (Request.QueryString["fromModal"] == null)
            // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("VerPdf.aspx?slot="+ Request.QueryString["slot"].ToString());
        else
            // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("VerPdf.aspx?slot=" + Request.QueryString["slot"].ToString() + "&fromModal=" + Request.QueryString["fromModal"].ToString());
    }
}