/*
 * Archivo: remembercode.aspx.cs
 * Propósito: Recuperación/recordatorio de código (OTP/validación).
 * Nota de auditoría: Este archivo fue documentado con comentarios descriptivos (sin alterar la lógica).
 * Fecha de documentación: 2026-02-11
 */

#region AUDITORIA - Documentación
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Code-behind de la página remembercode. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class remembercode : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();
    csEmail email = new csEmail();

    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //btnEnviar.Enabled = false;
            //alert.Visible = true;
            //lblMensaje.Text = "Para generar una nueva clave, comuniquese con el Administrador del sistema.";
        }
    }

    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnEnviar_Click(object sender, EventArgs e)
    {
        alert.Visible = false;

        if (cLogica.ValidarRecordarPassword(txtNoDocumento.Text.Trim(), txtEmail.Text.Trim(),
           Convert.ToInt16(drpRol.SelectedValue)))
        {
            if (cLogica.DtDatos.Rows.Count > 0)
            {
                if (email.SendMail(cLogica.DtDatos.Rows[0]["EmailBD"].ToString(), txtEmail.Text.Trim(),
                    cLogica.DtDatos.Rows[0]["Asunto"].ToString(),
                    cLogica.DtDatos.Rows[0]["Body"].ToString(),
                    string.Empty, null, cLogica.DtDatos.Rows[0]["Smtp"].ToString(),
                    cLogica.DtDatos.Rows[0]["Pass"].ToString(), 587, true))
                {
                    Session["email"] = txtEmail.Text.Trim();
                    Session["NoDoc"] = txtNoDocumento.Text.Trim();
                    Session["IdRol"] = drpRol.SelectedValue;
                    Session["IdAsesor"] = cLogica.DtDatos.Rows[0]["IdAsesor"].ToString();
                    Response.Redirect("codeemail.aspx");
                }
                else
                {
                    alert.Visible = true;
                    lblMensaje.Text = "Error enviado el correo.";
                }
            }
        }
        else
        {
            alert.Visible = true;
            lblMensaje.Text = cLogica.Mensaje;
        }                
    }
}
#endregion // AUDITORIA - Documentación
