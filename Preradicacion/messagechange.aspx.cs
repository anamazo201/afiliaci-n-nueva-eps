/*
 * Archivo: messagechange.aspx.cs
 * Propósito: Página de confirmación/mensajería posterior a cambios.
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
}
#endregion // AUDITORIA - Documentación
