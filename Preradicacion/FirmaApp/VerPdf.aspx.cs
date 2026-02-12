/*
 * Archivo: VerPdf.aspx.cs
 * Proyecto: FirmaApp (WebForms) - Código comentado para auditoría
 * Propósito: Visualización de un PDF (firmado o sin firmar) embebido en la página.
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
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Visualización de un PDF (firmado o sin firmar) embebido en la página.
/// </summary>
public partial class FirmaApp_VerPdf : System.Web.UI.Page
{
    
    #region Dependencias / Servicios
    // Servicios auxiliares usados por la página (BD, firmas, etc.).
    #endregion

string baseUrl = ConfigurationManager.AppSettings["DocsExterna"].ToString();
    string sUrl = string.Empty;
    string RutaFile = ConfigurationManager.AppSettings["RutaFileAFE"].ToString();

    protected void Page_Load(object sender, EventArgs e)
    {
        
        // Punto de entrada de la página: aquí se valida sesión, parámetros y se inicializa la vista.
if (!IsPostBack)
        {
            if (Session["token"] == null)
            {
                // Mensaje a mostrar en Message.aspx (información para el usuario)
                Session["msg"] = "(VER) No se encuentran datos necesarios para realizar la firma.";
                // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("Message.aspx?status=invalid");
            }
            else
            {
                //Validar si existe en sin firmados o en firmados
                // Verificación de existencia del documento en el servidor
                if (File.Exists(RutaFile + "\\" + Session["RutaFileName"].ToString() + "\\Firmados\\"+ Session["FileNamePdf"].ToString()))
                {
                    sUrl = baseUrl + "img/AFE/" + Session["RutaFileName"].ToString() + "/Firmados/" + Session["FileNamePdf"].ToString();
                }
                else 
                {
                    sUrl = baseUrl + "img/AFE/" + Session["RutaFileName"].ToString() + "/SinFirmar/" + Session["FileNamePdf"].ToString();
                }
                //Label1.Text = sUrl;   
                ltPdfViewer.Text = "<iframe src='" + sUrl + "'></iframe>";
            }

            //string url = ResolveUrl("~/Firmados/miDocumento.pdf");
            //ltPdfViewer.Text = "<iframe src='" + url + "'></iframe>";
        }
    }

    //protected void btnDescargar_Click(object sender, EventArgs e)
    //{

    //}
    protected void btnContinuarFirma_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["fromModal"] == null)
            // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("FirmaAFE.aspx?slot=" + Request.QueryString["slot"].ToString());
        else
            // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("FirmaAFE.aspx?slot=" + Request.QueryString["slot"].ToString() + "&fromModal=" + Request.QueryString["fromModal"].ToString());
    }
}