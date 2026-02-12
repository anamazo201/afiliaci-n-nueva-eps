/*
 * Archivo: WizardCopia.aspx.cs
 * AUDITORIA: Archivo documentado/comentado para facilitar revisión.
 * - No se modifica la lógica: solo se agregan comentarios y documentación XML.
 * Fecha: 2026-02-11
 */
#region Imports / Using

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

#endregion
#region Página / Clase WebForm

public partial class Wizard : System.Web.UI.Page
{
/// <summary>
/// Método: Page_Load.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CalcularPorcentaje(1,3);
            //ActualizarEstilosPaso(0, 0);
        }
    }
    /*
/// <summary>
/// Método: CalcularPorcentaje.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="Paso">Parámetro Paso.</param>
/// <param name="totalCampos">Parámetro totalCampos.</param>
/// <returns>Resultado del método.</returns>
    private int CalcularPorcentaje(int Paso,int totalCampos)
    {
        int llenos = 0;
        int porcentaje = 0;
        if (Paso == 1)
        {
            if (!string.IsNullOrWhiteSpace(ddlTipoDoc.SelectedValue)) llenos++;
            if (!string.IsNullOrWhiteSpace(txtDocumento.Text)) llenos++;
            if (!string.IsNullOrWhiteSpace(ddlAfiliacion.SelectedValue)) llenos++;

            porcentaje = (int)(((double)llenos / totalCampos) * 100);

            // Actualizar badge del paso 1 (puedes hacerlo para otros si quieres)
            badge1.InnerText = porcentaje + "%";
        }
        else if (Paso == 2)
        {
            if (!string.IsNullOrWhiteSpace(TextBox1.Text)) llenos++;
            if (!string.IsNullOrWhiteSpace(TextBox2.Text)) llenos++;
            if (!string.IsNullOrWhiteSpace(txtNoMatricula.Text)) llenos++;

            porcentaje = (int)(((double)llenos / totalCampos) * 100);

            // Actualizar badge del paso 1 (puedes hacerlo para otros si quieres)
            badge2.InnerText = porcentaje + "%";
            badge2.Style.Add("2","badge badge-danger");
        }
        //int totalCampos = 3;



        return porcentaje;
    }
    */

/// <summary>
/// Método: CalcularPorcentaje.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="paso">Parámetro paso.</param>
/// <param name="totalCampos">Parámetro totalCampos.</param>
/// <returns>Resultado del método.</returns>
    private int CalcularPorcentaje(int paso, int totalCampos)
    {
        int llenos = 0;

        switch (paso)
        {
            case 1:
                if (!string.IsNullOrWhiteSpace(ddlTipoDoc.SelectedValue)) llenos++;
                if (!string.IsNullOrWhiteSpace(txtDocumento.Text)) llenos++;
                if (!string.IsNullOrWhiteSpace(ddlAfiliacion.SelectedValue)) llenos++;
                break;
            case 2:
                if (!string.IsNullOrWhiteSpace(TextBox1.Text)) llenos++;
                if (!string.IsNullOrWhiteSpace(TextBox2.Text)) llenos++;
                if (!string.IsNullOrWhiteSpace(txtNoMatricula.Text)) llenos++;
                break;
            case 3:
                // Añade campos si aplica
                break;
        }

        int porcentaje = (int)(((double)llenos / totalCampos) * 100);

        // Actualizar visualmente
        ActualizarBadgeVisual(paso, porcentaje);

        return porcentaje;
    }

/// <summary>
/// Método: ActualizarBadgeVisual.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="paso">Parámetro paso.</param>
/// <param name="porcentaje">Parámetro porcentaje.</param>
    private void ActualizarBadgeVisual(int paso, int porcentaje)
    {
        HtmlGenericControl badge = null;

        switch (paso)
        {
            case 1:
                badge = badge1;
                break;
            case 2:
                badge = badge2;
                break;
            case 3:
                badge = badge3;
                break;
            case 4:
                badge = badge4;
                break;
        }

        if (badge != null)
        {
            badge.InnerText = porcentaje + "%";
            EstablecerColorBadge(badge, porcentaje);
        }
    }

/// <summary>
/// Método: EstablecerColorBadge.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="badge">Parámetro badge.</param>
/// <param name="porcentaje">Parámetro porcentaje.</param>
    private void EstablecerColorBadge(HtmlGenericControl badge, int porcentaje)
    {
        string css = "badge ";

        if (porcentaje == 100)
            css += "badge-success";
        else if (porcentaje >= 50)
            css += "badge-warning";
        else
            css += "badge-danger";

        badge.Attributes["class"] = css;
    }
/// <summary>
/// Método: btnNext1_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnNext1_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 1;
        CalcularPorcentaje(1,3);
    }

/// <summary>
/// Método: btnBack1_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnBack1_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 0;
       
    }

/// <summary>
/// Método: btnNext2_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnNext2_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 2;
        CalcularPorcentaje(2,3);
    }

/// <summary>
/// Método: btnBack2_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnBack2_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 1;
    }

/// <summary>
/// Método: btnNext3_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnNext3_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 3;
        CalcularPorcentaje(3,0);
    }

/// <summary>
/// Método: btnBack3_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnBack3_Click(object sender, EventArgs e)
    {
        WizardView.ActiveViewIndex = 2;
    }
}
#endregion
