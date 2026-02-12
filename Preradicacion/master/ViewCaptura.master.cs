// ============================================================================
// Archivo: ViewCaptura.master.cs
// Propósito: MasterPage de solo lectura para pantallas de Captura (vista).
// Notas de auditoría:
// - Este archivo contiene comentarios técnicos para mejorar la trazabilidad y el mantenimiento.
// - No se modifica la lógica funcional; solo se documenta el flujo y responsabilidades.
// Fecha: 2026-02-11
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// MasterPage (master_ViewCaptura): centraliza elementos comunes de UI y eventos del ciclo de vida
/// para las páginas que la heredan (menú, encabezado, scripts, validaciones ligeras, etc.).
/// </summary>
public partial class master_ViewCaptura : System.Web.UI.MasterPage
{
    csUsuario cUsuario = new csUsuario();

    /// <summary>
    /// Evento del ciclo de vida: se ejecuta al cargar la página.
    /// Aquí se suelen inicializar controles, validar sesión/roles o registrar scripts.
    /// </summary>
    /// <param name="sender">Origen del evento.</param>
    /// <param name="e">Argumentos del evento.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cUsuario = (csUsuario)Session["Usuario"];
            if (Session["Usuario"] != null)
            {
                if (cUsuario.IdRol == "3" || cUsuario.IdRol == "4")
                {
                    lblUser1.Text = cUsuario.NombreCompleto;
                    lblUser.Text = cUsuario.NombreCompleto;
                    lbluser2.Text = cUsuario.NombreCompleto;
                    lblRol.Text = cUsuario.Rol;
                }
                else
                {
                    Response.Redirect("../../login.aspx");
                }
            }
            else
            {
                Response.Redirect("../../login.aspx");
            }
        }
    }
}
