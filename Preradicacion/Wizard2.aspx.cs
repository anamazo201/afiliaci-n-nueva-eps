/*
 * Archivo: Wizard2.aspx.cs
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
using System.Web.UI.WebControls;

#endregion
#region Página / Clase WebForm

public partial class Wizard2 : System.Web.UI.Page
{
    // Almacena paso actual en ViewState
    private int CurrentStep
    {
        get
        {
            object o = ViewState["CurrentStep"];
            return (o == null) ? 1 : (int)o;
        }
        set
        {
            ViewState["CurrentStep"] = value;
        }
    }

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
            CurrentStep = 1;
        }
        ShowStep();
    }

/// <summary>
/// Método: ShowStep.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
    private void ShowStep()
    {
        // Paneles
        pnlStep1.CssClass = (CurrentStep == 1) ? "step-panel active" : "step-panel";
        pnlStep2.CssClass = (CurrentStep == 2) ? "step-panel active" : "step-panel";
        pnlStep3.CssClass = (CurrentStep == 3) ? "step-panel active" : "step-panel";
        //pnlStep4.CssClass = (CurrentStep == 4) ? "step-panel active" : "step-panel";

        // Nav items: usar Attributes["class"]
        navStep1.Attributes["class"] = "nav-link";
        navStep2.Attributes["class"] = "nav-link";
        navStep3.Attributes["class"] = "nav-link";
        navStep4.Attributes["class"] = "nav-link";

        if (CurrentStep > 1)
        {
            navStep1.Attributes["class"] += " completed";
        }
        if (CurrentStep == 1)
        {
            navStep1.Attributes["class"] += " active";
        }
        else if (CurrentStep == 2)
        {
            navStep2.Attributes["class"] += " active";
        }
        else if (CurrentStep == 3)
        {
            navStep3.Attributes["class"] += " active";
        }
        else if (CurrentStep == 4)
        {
            navStep4.Attributes["class"] += " active";
        }
    }

/// <summary>
/// Método: btnNext1_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnNext1_Click(object sender, EventArgs e)
    {
        Page.Validate("vgStep1");
        if (Page.IsValid)
        {
            CurrentStep = 2;
        }
        ShowStep();
    }

/// <summary>
/// Método: btnPrev2_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnPrev2_Click(object sender, EventArgs e)
    {
        CurrentStep = 1;
        ShowStep();
    }

/// <summary>
/// Método: btnNext2_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnNext2_Click(object sender, EventArgs e)
    {
        Page.Validate("vgStep2");
        if (Page.IsValid)
        {
            // Lógica final
            //Response.Write("<script>alert('¡Flujo completado!');</script>");
            CurrentStep = 3;
        }
        ShowStep();       

    }

/// <summary>
/// Método: btnNext3_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnNext3_Click(object sender, EventArgs e)
    {
        Page.Validate("vgStep3");
        if (Page.IsValid)
        {
            // Lógica final
            //Response.Write("<script>alert('¡Flujo completado!');</script>");
            CurrentStep = 4;
        }
        ShowStep();
    }

/// <summary>
/// Método: btnPrev3_Click.
/// Documentado para auditoría (intención/flujo general).
/// </summary>
/// <param name="sender">Parámetro sender.</param>
/// <param name="e">Parámetro e.</param>
    protected void btnPrev3_Click(object sender, EventArgs e)
    {
        CurrentStep = 2;
        ShowStep();
    }
}
#endregion
