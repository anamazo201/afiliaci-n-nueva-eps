// ============================================================================
// Archivo: MasterTipificacion.master.cs
// Propósito: MasterPage base para pantallas de Tipificación.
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
/// MasterPage (master_MasterTipificacion): centraliza elementos comunes de UI y eventos del ciclo de vida
/// para las páginas que la heredan (menú, encabezado, scripts, validaciones ligeras, etc.).
/// </summary>
public partial class master_MasterTipificacion : System.Web.UI.MasterPage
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
            if (Session["Usuario"] != null)
            {
                cUsuario = (csUsuario)Session["Usuario"];
                if (cUsuario.IdRol != "8")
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
