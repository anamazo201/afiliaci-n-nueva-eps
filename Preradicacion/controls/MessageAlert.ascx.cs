#region Código
/*
 * Archivo: MessageAlert.ascx.cs
 * Propósito: Código-behind de control de usuario (ASP.NET WebForms).
 * Nota de auditoría: Se agregan comentarios/documentación para mejorar trazabilidad y mantenibilidad,
 * sin modificar la lógica funcional ni el comportamiento del sistema.
 * Fecha de documentación: 2026-02-11
 */

﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Controls_MessageAlert : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void MensajeAlert(string txt)
    {
        alert.Visible = true;
        lblMensaje.Text = txt;       
    }

    public void Ocultar()
    {
        alert.Visible = false;
        lblMensaje.Text = string.Empty;
    }
}
#endregion // Código
