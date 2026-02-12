/*
 * Archivo: codeemail.aspx.cs
 * Propósito: Envío y validación de código por correo.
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
/// Code-behind de la página codeemail. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class codeemail : System.Web.UI.Page
{
    csLogic cLogica = new csLogic();
    csEmail email = new csEmail();
    csUsuario cUsuario = new csUsuario();

    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["email"] != null && Session["IdAsesor"] != null)
            {
                lblEmail.Text = Session["email"].ToString();
                txtDigit1.Focus();
            }
            else
                Response.Redirect("login.aspx");
            
        }
    }
    /// <summary>
    /// Manejador de evento de clic de un control de la interfaz.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnValidate_Click(object sender, EventArgs e)
    {
        alert.Visible = false;
        // Concatenar los 6 dígitos
        string enteredCode = txtDigit1.Text
                           + txtDigit2.Text
                           + txtDigit3.Text
                           + txtDigit4.Text
                           + txtDigit5.Text
                           + txtDigit6.Text;

        // Supongamos que el código real está en Session["RecoveryCode"]
        //var realCode = Session["RecoveryCode"] as string;

        if (cLogica.ValidaCodeEmail(Session["IdAsesor"].ToString(), enteredCode))
        {
            cUsuario.IdAsesor = Session["IdAsesor"].ToString();
            Session["Usuario"] = cUsuario;
            Response.Redirect("change.aspx");
        }
        else
        {
            alert.Visible = true;
            lblMensaje.Text = cLogica.Mensaje;
        }
        /*
        if (realCode != null && enteredCode == realCode)
        {
            // Código válido: redirigir a resetear contraseña
            Response.Redirect("change.aspx");
        }
        else
        {
            lblError.Text = "Código inválido. Intenta de nuevo.";
        }*/
    }

    /// <summary>
    /// Envía notificación/código por correo y gestiona el resultado.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void lnkResend_Click(object sender, EventArgs e)
    {
        // Aquí disparas tu lógica de reenvío de correo
        // Por ejemplo: EmailService.ResendRecoveryCode(userEmail);

        if (cLogica.ValidarRecordarPassword(Session["NoDoc"].ToString(), Session["email"].ToString(),
               Convert.ToInt16(Session["IdRol"].ToString())))
        {
            if (cLogica.DtDatos.Rows.Count > 0)
            {
                if (email.SendMail(cLogica.DtDatos.Rows[0]["EmailBD"].ToString(), Session["email"].ToString(),
                    cLogica.DtDatos.Rows[0]["Asunto"].ToString(),
                    cLogica.DtDatos.Rows[0]["Body"].ToString(),
                    string.Empty, null, "smtp.gmail.com",
                    cLogica.DtDatos.Rows[0]["Pass"].ToString(), 587, true))
                {
                    // Antes envio el correo y luego muestro la alerta con este panel
                    pnlAlert.Visible = true;
                }
                else
                {
                    alert.Visible = true;
                    lblMensaje.Text = cLogica.Mensaje;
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
