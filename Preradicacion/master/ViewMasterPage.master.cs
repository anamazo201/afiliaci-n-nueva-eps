// ============================================================================
// Archivo: ViewMasterPage.master.cs
// Propósito: MasterPage de solo lectura para navegación/visualización.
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
/// MasterPage (master_MasterPage): centraliza elementos comunes de UI y eventos del ciclo de vida
/// para las páginas que la heredan (menú, encabezado, scripts, validaciones ligeras, etc.).
/// </summary>
public partial class master_MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
}
