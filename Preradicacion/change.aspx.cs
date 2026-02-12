/*
 * Archivo: change.aspx.cs
 * Propósito: Gestión de cambio/actualización (por ejemplo contraseña o datos).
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
using System.Net;
using System.IO;
using System.Configuration;
using Newtonsoft.Json.Linq;

/// <summary>
/// Code-behind de la página login. Implementa lógica de UI y flujo del proceso.
/// </summary>
public partial class login : System.Web.UI.Page
{
    csUsuario cUsuario = new csUsuario();
    protected ListItem lst = new ListItem("Seleccionar", "-1");
    csLogic cLogica = new csLogic();

    /// <summary>
    /// Manejador de ciclo de vida de la página WebForms.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cUsuario = (csUsuario)Session["Usuario"];
            if (cUsuario == null)
            {
                Response.Redirect("login.aspx");
            }
        }
    }

    /// <summary>
    /// Ejecuta la lógica de autenticación/validación de credenciales.
    /// </summary>
    /// <param name="sender">Parámetro del método.</param>
    /// <param name="e">Parámetro del método.</param>
    protected void btnLogin_Click(object sender, EventArgs e)
    {           
        alert.Visible = false;

        if (txtContraseña.Text.Trim() != txtNuevaContraseña.Text.Trim())
        {
            lblMensaje.Text = "Las contraseñas digitadas deben ser iguales, por favor verifique.";          
        }
        else
        {
            if (txtContraseña.Text.Length < 6 || txtContraseña.Text.Length > 16)
            {
                lblMensaje.Text = "La contraseña debe ser mínimo de 6 y máximo 16 caracteres.";
            }
            else
            {
                cUsuario = (csUsuario)Session["Usuario"];
                if (cLogica.Change(Convert.ToInt32(cUsuario.IdAsesor), txtContraseña.Text.Trim()))
                {
                    Response.Redirect("messagechange.aspx");
                }
                else
                {
                    lblMensaje.Text = cLogica.Mensaje;
                }
            }
                      
        }
        alert.Visible = true;
    }

}
#endregion // AUDITORIA - Documentación
