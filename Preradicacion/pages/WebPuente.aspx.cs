// =============================================================================
// Archivo: WebPuente.aspx.cs
// Propósito: Código-behind (ASP.NET WebForms) - documentado para auditoría.
// Nota de auditoría:
//   - Se agregan comentarios y documentación XML sin alterar la lógica.
//   - Se resaltan puntos críticos: validaciones, manejo de sesión, acceso a datos,
//     serialización, y control de errores.
// Fecha de documentación: 2026-02-11
// =============================================================================

﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

#region WebForms Code-Behind (documentado para auditoría)

public partial class master_Default : System.Web.UI.Page
{
    private csUsuario cUsuarios = new csUsuario();
    //clAll clOpeAll = new clAll();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cUsuarios = (csUsuario)(/* Auditoría: uso de sesión para mantener contexto del usuario */ Session["Usuario"]);

            if (cUsuarios != null)
            {
                //if (cUsuarios.CerrarSesion(1))
                //{
                   
                //}
                Session.Abandon();
                Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
            }
            // Auditoría: redirección de flujo según validación/estado del proceso.
            Response.Redirect("../login.aspx");
        }
    }
}

#endregion