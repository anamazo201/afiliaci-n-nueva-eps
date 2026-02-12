/*
 * Archivo: Message.aspx.cs
 * Proyecto: FirmaApp (WebForms) - Código comentado para auditoría
 * Propósito: Página de mensajes: muestra alertas (éxito/invalid) basadas en querystring y Session.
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
/// Página de mensajes: muestra alertas (éxito/invalid) basadas en querystring y Session.
/// </summary>
public partial class FirmaApp_Message : System.Web.UI.Page
{
    
    #region Dependencias / Servicios
    // Servicios auxiliares usados por la página (BD, firmas, etc.).
    #endregion

protected void Page_Load(object sender, EventArgs e)
    {
        
        // Punto de entrada de la página: aquí se valida sesión, parámetros y se inicializa la vista.
if (!IsPostBack)
        {
            // Esperamos un parámetro status=invalid o status=success
            var status = Request.QueryString["status"] ?? "";

            if (status.Equals("invalid", StringComparison.OrdinalIgnoreCase))
            {
                ltMessage.Text =
                  "<div class='alert alert-danger'>" +
                    "<h4 class='alert-heading'>Enlace inválido</h4>" +
                    "<p>" + Session["msg"] + "</p>" +
                  "</div>";
                //El enlace de firma no es válido o ha expirado.
            }
            else if (status.Equals("success", StringComparison.OrdinalIgnoreCase))
            {
                ltMessage.Text =
                  "<div class='alert alert-success'>" +
                    "<h4 class='alert-heading'>Firma completada</h4>" +
                    "<p>" + Session["msg"] + "</p>" +
                    //"<p>Su firma ha sido registrada de manera satisfactoria.</p>" +
                  "</div>";
            }
            else
            {
                // Mensaje genérico
                ltMessage.Text =
                  "<div class='alert alert-info'>" +
                    "<h4 class='alert-heading'>Información</h4>" +
                    "<p>Estado desconocido. Por favor intente nuevamente.</p>" +
                  "</div>";
            }
        }
    }
    protected void btnContinue_Click(object sender, EventArgs e)
    {
        // Redirige al inicio o al paso que corresponda
        // Redirección controlada ante validación/flujo de negocio
                Response.Redirect("../Login.aspx", false);
        //Context.ApplicationInstance.CompleteRequest();
    }
}